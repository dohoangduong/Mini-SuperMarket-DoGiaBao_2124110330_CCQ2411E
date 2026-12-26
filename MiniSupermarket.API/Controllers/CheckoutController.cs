using System.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers
{
    // Tiết 5: API Thanh toán POS & Hủy đơn Hoàn kho chuẩn ACID với ADO.NET SqlTransaction
    [Route("api/[controller]")]
    [ApiController]
    public class CheckoutController : ControllerBase
    {
        private readonly string _connectionString;

        public CheckoutController(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Chưa cấu hình chuỗi kết nối DefaultConnection.");
        }

        // POST /api/checkout — Xử lý thanh toán giỏ hàng POS trọn gói trong SqlTransaction
        [HttpPost]
        public async Task<IActionResult> ProcessCheckout([FromBody] CheckoutRequestDto? request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.CashierUsername))
            {
                return BadRequest(new
                {
                    success = false,
                    message = "Thiếu thông tin tài khoản thu ngân (CashierUsername)!"
                });
            }

            if (request.Items == null || request.Items.Count == 0)
            {
                return BadRequest(new
                {
                    success = false,
                    message = "Giỏ hàng trống, vui lòng chọn ít nhất 1 sản phẩm để thanh toán!"
                });
            }

            if (request.Items.Any(i => i.Quantity <= 0))
            {
                return BadRequest(new
                {
                    success = false,
                    message = "Số lượng mua của từng mặt hàng phải lớn hơn 0!"
                });
            }

            string cashierUsername = request.CashierUsername.Trim();
            int? validCustomerId = (request.CustomerId.HasValue && request.CustomerId.Value > 0)
                ? request.CustomerId.Value
                : null;

            await using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync();
            await using var transaction = (SqlTransaction)await conn.BeginTransactionAsync();

            try
            {
                // Tra cứu UserId hợp lệ từ bảng Users theo CashierUsername ngay trong Transaction
                int userId = await ResolveCashierUserIdAsync(conn, transaction, cashierUsername);

                // Nếu truyền CustomerId > 0, kiểm tra khách hàng có tồn tại
                if (validCustomerId.HasValue)
                {
                    const string checkCustomerSql = "SELECT COUNT(1) FROM Customers WHERE CustomerId = @CustId";
                    await using var checkCustCmd = new SqlCommand(checkCustomerSql, conn, transaction);
                    checkCustCmd.Parameters.Add("@CustId", SqlDbType.Int).Value = validCustomerId.Value;
                    object? custCount = await checkCustCmd.ExecuteScalarAsync();
                    int exists = (custCount != null && custCount != DBNull.Value) ? Convert.ToInt32(custCount) : 0;
                    if (exists == 0)
                    {
                        throw new InvalidOperationException($"Không tìm thấy khách hàng thành viên có CustomerId = {validCustomerId.Value}!");
                    }
                }

                // Bước 1: Tạo hóa đơn tổng quát trong bảng Orders & thu lấy OrderId bằng OUTPUT INSERTED.OrderId + ExecuteScalar
                DateTime now = DateTime.Now;
                string orderCode = $"HD-{now:yyyyMMdd}-{Random.Shared.Next(1000, 9999)}";
                int totalItems = request.Items.Sum(i => i.Quantity);
                decimal finalAmount = request.Items.Sum(i => i.UnitPrice * i.Quantity);
                int rewardPoints = (int)(finalAmount / 10000m);

                const string insertOrderSql = @"
                    INSERT INTO Orders (OrderCode, OrderDate, CashierUsername, TotalItems, TotalAmount, RewardPoints, Status, CustomerId, UserId)
                    OUTPUT INSERTED.OrderId
                    VALUES (@OrderCode, @OrderDate, @CashierUsername, @TotalItems, @TotalAmount, @RewardPoints, N'Hoàn thành', @CustomerId, @UserId)";

                int orderId;
                await using (var orderCmd = new SqlCommand(insertOrderSql, conn, transaction))
                {
                    orderCmd.Parameters.Add("@OrderCode", SqlDbType.NVarChar, 50).Value = orderCode;
                    orderCmd.Parameters.Add("@OrderDate", SqlDbType.DateTime2).Value = now;
                    orderCmd.Parameters.Add("@CashierUsername", SqlDbType.NVarChar, 50).Value = cashierUsername;
                    orderCmd.Parameters.Add("@TotalItems", SqlDbType.Int).Value = totalItems;
                    orderCmd.Parameters.Add("@TotalAmount", SqlDbType.Decimal).Value = finalAmount;
                    orderCmd.Parameters.Add("@RewardPoints", SqlDbType.Int).Value = rewardPoints;
                    orderCmd.Parameters.Add("@CustomerId", SqlDbType.Int).Value = (object?)validCustomerId ?? DBNull.Value;
                    orderCmd.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;

                    object? insertedId = await orderCmd.ExecuteScalarAsync();
                    if (insertedId == null || insertedId == DBNull.Value)
                    {
                        throw new InvalidOperationException("Không thể khởi tạo mã hóa đơn mới.");
                    }

                    orderId = Convert.ToInt32(insertedId);
                }

                // Bước 2 & 3: Duyệt từng sản phẩm -> kiểm tra tồn kho bằng SqlDataReader -> lưu OrderDetails -> trừ kho Products
                decimal computedFinalAmount = 0m;

                foreach (var item in request.Items)
                {
                    string productName;
                    decimal dbPrice;
                    int currentStock;

                    const string checkStockSql = @"
                        SELECT ProductName, Price, StockQuantity
                        FROM Products
                        WHERE ProductId = @ProductId";

                    await using (var stockCmd = new SqlCommand(checkStockSql, conn, transaction))
                    {
                        stockCmd.Parameters.Add("@ProductId", SqlDbType.Int).Value = item.ProductId;
                        await using var reader = await stockCmd.ExecuteReaderAsync();
                        if (!await reader.ReadAsync())
                        {
                            throw new InvalidOperationException($"Sản phẩm có ProductId = {item.ProductId} không tồn tại!");
                        }

                        productName = reader["ProductName"] != DBNull.Value ? Convert.ToString(reader["ProductName"]) ?? string.Empty : string.Empty;
                        dbPrice = reader["Price"] != DBNull.Value ? Convert.ToDecimal(reader["Price"]) : 0m;
                        currentStock = reader["StockQuantity"] != DBNull.Value ? Convert.ToInt32(reader["StockQuantity"]) : 0;
                    } // Đóng hoàn toàn SqlDataReader trước khi chạy lệnh INSERT / UPDATE tiếp theo trên cùng kết nối

                    if (currentStock < item.Quantity)
                    {
                        throw new InvalidOperationException(
                            $"Sản phẩm '{productName}' (ID = {item.ProductId}) không đủ tồn kho! Hiện còn {currentStock}, khách mua {item.Quantity}.");
                    }

                    decimal unitPrice = item.UnitPrice > 0 ? item.UnitPrice : dbPrice;
                    decimal lineTotal = unitPrice * item.Quantity;
                    computedFinalAmount += lineTotal;

                    const string insertDetailSql = @"
                        INSERT INTO OrderDetails (OrderId, ProductId, Quantity, UnitPrice, LineTotal)
                        VALUES (@OrderId, @ProductId, @Quantity, @UnitPrice, @LineTotal)";

                    await using (var detailCmd = new SqlCommand(insertDetailSql, conn, transaction))
                    {
                        detailCmd.Parameters.Add("@OrderId", SqlDbType.Int).Value = orderId;
                        detailCmd.Parameters.Add("@ProductId", SqlDbType.Int).Value = item.ProductId;
                        detailCmd.Parameters.Add("@Quantity", SqlDbType.Int).Value = item.Quantity;
                        detailCmd.Parameters.Add("@UnitPrice", SqlDbType.Decimal).Value = unitPrice;
                        detailCmd.Parameters.Add("@LineTotal", SqlDbType.Decimal).Value = lineTotal;
                        await detailCmd.ExecuteNonQueryAsync();
                    }

                    const string deductStockSql = @"
                        UPDATE Products
                        SET StockQuantity = StockQuantity - @Quantity
                        WHERE ProductId = @ProductId";

                    await using (var deductCmd = new SqlCommand(deductStockSql, conn, transaction))
                    {
                        deductCmd.Parameters.Add("@Quantity", SqlDbType.Int).Value = item.Quantity;
                        deductCmd.Parameters.Add("@ProductId", SqlDbType.Int).Value = item.ProductId;
                        await deductCmd.ExecuteNonQueryAsync();
                    }
                }

                // Đồng bộ lại tổng tiền & điểm thưởng nếu client không truyền sẵn UnitPrice
                if (computedFinalAmount != finalAmount)
                {
                    finalAmount = computedFinalAmount;
                    rewardPoints = (int)(finalAmount / 10000m);

                    const string syncOrderSql = @"
                        UPDATE Orders
                        SET TotalAmount = @TotalAmount, RewardPoints = @RewardPoints
                        WHERE OrderId = @OrderId";

                    await using var syncCmd = new SqlCommand(syncOrderSql, conn, transaction);
                    syncCmd.Parameters.Add("@TotalAmount", SqlDbType.Decimal).Value = finalAmount;
                    syncCmd.Parameters.Add("@RewardPoints", SqlDbType.Int).Value = rewardPoints;
                    syncCmd.Parameters.Add("@OrderId", SqlDbType.Int).Value = orderId;
                    await syncCmd.ExecuteNonQueryAsync();
                }

                // Bước 4: Cộng điểm tích lũy khách hàng thân thiết (nếu có CustomerId > 0 và rewardPoints > 0)
                int rewardPointsAdded = 0;
                if (validCustomerId.HasValue && rewardPoints > 0)
                {
                    const string addPointsSql = @"
                        UPDATE Customers
                        SET RewardPoints = RewardPoints + @Points
                        WHERE CustomerId = @CustomerId";

                    await using var pointsCmd = new SqlCommand(addPointsSql, conn, transaction);
                    pointsCmd.Parameters.Add("@Points", SqlDbType.Int).Value = rewardPoints;
                    pointsCmd.Parameters.Add("@CustomerId", SqlDbType.Int).Value = validCustomerId.Value;
                    await pointsCmd.ExecuteNonQueryAsync();
                    rewardPointsAdded = rewardPoints;
                }

                // Bước 5: Xác nhận hoàn tất giao dịch ACID
                await transaction.CommitAsync();

                return Ok(new
                {
                    success = true,
                    message = "Thanh toán hóa đơn thành công!",
                    orderId,
                    orderCode,
                    totalItems,
                    finalAmount,
                    rewardPointsAdded
                });
            }
            catch (Exception ex)
            {
                // Bước 6: Hoàn tác (Rollback) toàn bộ thao tác nếu có bất kỳ lỗi nào xảy ra
                try
                {
                    await transaction.RollbackAsync();
                }
                catch
                {
                    // Bỏ qua nếu transaction đã tự động hủy do kết nối
                }

                return BadRequest(new
                {
                    success = false,
                    message = "Thanh toán thất bại — Hệ thống đã hoàn tác (Rollback) bảo toàn tồn kho!",
                    errorDetail = ex.Message
                });
            }
        }

        // DELETE /api/checkout/cancel/{orderId} — Hủy đơn hàng, hoàn trả tồn kho & khấu trừ điểm thưởng chuẩn ACID
        [HttpDelete("cancel/{orderId:int}")]
        public async Task<IActionResult> CancelOrder(int orderId)
        {
            if (orderId <= 0)
            {
                return BadRequest(new { success = false, message = "Mã đơn hàng không hợp lệ!" });
            }

            await using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync();
            await using var transaction = (SqlTransaction)await conn.BeginTransactionAsync();

            try
            {
                // 1. Đọc thông tin CustomerId, RewardPoints, OrderCode của đơn hàng cần hủy
                string orderCode;
                int? customerId;
                int rewardPoints;

                const string getOrderSql = @"
                    SELECT OrderCode, CustomerId, RewardPoints
                    FROM Orders
                    WHERE OrderId = @OrderId";

                await using (var orderCmd = new SqlCommand(getOrderSql, conn, transaction))
                {
                    orderCmd.Parameters.Add("@OrderId", SqlDbType.Int).Value = orderId;
                    await using var reader = await orderCmd.ExecuteReaderAsync();
                    if (!await reader.ReadAsync())
                    {
                        throw new InvalidOperationException($"Không tìm thấy đơn hàng có mã ID = {orderId}!");
                    }

                    orderCode = reader["OrderCode"] != DBNull.Value ? Convert.ToString(reader["OrderCode"]) ?? $"#{orderId}" : $"#{orderId}";
                    customerId = reader["CustomerId"] != DBNull.Value ? Convert.ToInt32(reader["CustomerId"]) : null;
                    rewardPoints = reader["RewardPoints"] != DBNull.Value ? Convert.ToInt32(reader["RewardPoints"]) : 0;
                }

                // 2. Đọc danh sách các dòng sản phẩm trong OrderDetails để hoàn kho
                var orderItems = new List<(int ProductId, int Quantity)>();
                const string getDetailsSql = @"
                    SELECT ProductId, Quantity
                    FROM OrderDetails
                    WHERE OrderId = @OrderId";

                await using (var detailsCmd = new SqlCommand(getDetailsSql, conn, transaction))
                {
                    detailsCmd.Parameters.Add("@OrderId", SqlDbType.Int).Value = orderId;
                    await using var reader = await detailsCmd.ExecuteReaderAsync();
                    while (await reader.ReadAsync())
                    {
                        int prodId = reader["ProductId"] != DBNull.Value ? Convert.ToInt32(reader["ProductId"]) : 0;
                        int qty = reader["Quantity"] != DBNull.Value ? Convert.ToInt32(reader["Quantity"]) : 0;
                        if (prodId > 0 && qty > 0)
                        {
                            orderItems.Add((prodId, qty));
                        }
                    }
                }

                // 3. Cộng hoàn trả lại StockQuantity vào bảng Products
                const string restoreStockSql = @"
                    UPDATE Products
                    SET StockQuantity = StockQuantity + @Quantity
                    WHERE ProductId = @ProductId";

                foreach (var (prodId, qty) in orderItems)
                {
                    await using var restoreCmd = new SqlCommand(restoreStockSql, conn, transaction);
                    restoreCmd.Parameters.Add("@Quantity", SqlDbType.Int).Value = qty;
                    restoreCmd.Parameters.Add("@ProductId", SqlDbType.Int).Value = prodId;
                    await restoreCmd.ExecuteNonQueryAsync();
                }

                // 4. Khấu trừ lại điểm tích lũy của khách hàng (không cho phép điểm âm)
                int pointsDeducted = 0;
                if (customerId.HasValue && customerId.Value > 0 && rewardPoints > 0)
                {
                    const string deductPointsSql = @"
                        UPDATE Customers
                        SET RewardPoints = CASE
                            WHEN RewardPoints >= @Pts THEN RewardPoints - @Pts
                            ELSE 0
                        END
                        WHERE CustomerId = @CustomerId";

                    await using var deductPtsCmd = new SqlCommand(deductPointsSql, conn, transaction);
                    deductPtsCmd.Parameters.Add("@Pts", SqlDbType.Int).Value = rewardPoints;
                    deductPtsCmd.Parameters.Add("@CustomerId", SqlDbType.Int).Value = customerId.Value;
                    await deductPtsCmd.ExecuteNonQueryAsync();
                    pointsDeducted = rewardPoints;
                }

                // 5. Xóa bảng con OrderDetails trước, sau đó xóa bảng cha Orders
                await using (var delDetailsCmd = new SqlCommand("DELETE FROM OrderDetails WHERE OrderId = @OrderId", conn, transaction))
                {
                    delDetailsCmd.Parameters.Add("@OrderId", SqlDbType.Int).Value = orderId;
                    await delDetailsCmd.ExecuteNonQueryAsync();
                }

                await using (var delOrderCmd = new SqlCommand("DELETE FROM Orders WHERE OrderId = @OrderId", conn, transaction))
                {
                    delOrderCmd.Parameters.Add("@OrderId", SqlDbType.Int).Value = orderId;
                    await delOrderCmd.ExecuteNonQueryAsync();
                }

                // 6. Commit hoàn tất giao dịch hủy đơn
                await transaction.CommitAsync();

                return Ok(new
                {
                    success = true,
                    message = $"Đã hủy đơn hàng #{orderId} ({orderCode}) và hoàn trả tồn kho thành công!",
                    orderId,
                    orderCode,
                    restoredItems = orderItems.Sum(x => x.Quantity),
                    pointsDeducted
                });
            }
            catch (Exception ex)
            {
                try
                {
                    await transaction.RollbackAsync();
                }
                catch
                {
                    // Bỏ qua nếu transaction đã kết thúc
                }

                return BadRequest(new
                {
                    success = false,
                    message = "Không thể hủy đơn hàng — Hệ thống đã hoàn tác (Rollback) an toàn!",
                    errorDetail = ex.Message
                });
            }
        }

        private static async Task<int> ResolveCashierUserIdAsync(SqlConnection conn, SqlTransaction tx, string cashierUsername)
        {
            const string findUserSql = "SELECT TOP 1 UserId FROM Users WHERE LOWER(Username) = LOWER(@Username)";
            await using (var findCmd = new SqlCommand(findUserSql, conn, tx))
            {
                findCmd.Parameters.Add("@Username", SqlDbType.NVarChar, 50).Value = cashierUsername;
                object? found = await findCmd.ExecuteScalarAsync();
                if (found != null && found != DBNull.Value)
                {
                    return Convert.ToInt32(found);
                }
            }

            const string fallbackSql = "SELECT TOP 1 UserId FROM Users ORDER BY CASE WHEN Role = 'Cashier' THEN 0 ELSE 1 END, UserId";
            await using var fallbackCmd = new SqlCommand(fallbackSql, conn, tx);
            object? fallbackId = await fallbackCmd.ExecuteScalarAsync();
            if (fallbackId != null && fallbackId != DBNull.Value)
            {
                return Convert.ToInt32(fallbackId);
            }

            throw new InvalidOperationException("Hệ thống chưa có dữ liệu nhân viên trong bảng Users.");
        }
    }
}
