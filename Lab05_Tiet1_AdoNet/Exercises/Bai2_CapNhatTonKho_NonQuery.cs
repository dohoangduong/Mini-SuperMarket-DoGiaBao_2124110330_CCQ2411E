using System.Data;
using Microsoft.Data.SqlClient;

namespace Lab05_Tiet1_AdoNet.Exercises
{
    // Bài 2 (Tiết 1): Sử dụng ExecuteNonQuery() + SqlParameter tường minh kiểu dữ liệu chống SQL Injection
    public static class Bai2_CapNhatTonKho_NonQuery
    {
        public static void Run(string connString)
        {
            Console.WriteLine("--- [BÀI 2] CẬP NHẬT TỒN KHO BẰNG EXECUTENONQUERY() & SQLPARAMETER ---");

            Console.Write("Nhập mã sản phẩm cần cập nhật (nhấn Enter để chọn mặc định ID = 1): ");
            string? idInput = Console.ReadLine()?.Trim();
            int productId = string.IsNullOrEmpty(idInput) ? 1 : (int.TryParse(idInput, out int parsedId) ? parsedId : -1);

            if (productId <= 0)
            {
                Console.WriteLine("Mã sản phẩm phải là số nguyên dương.");
                return;
            }

            using var conn = new SqlConnection(connString);
            conn.Open();

            // Đọc tồn kho hiện tại để hiển thị đối chiếu
            int currentStock = 0;
            string productName = string.Empty;
            const string selectSql = "SELECT ProductName, StockQuantity FROM Products WHERE ProductId = @Id";
            using (var selectCmd = new SqlCommand(selectSql, conn))
            {
                selectCmd.Parameters.Add("@Id", SqlDbType.Int).Value = productId;
                using SqlDataReader reader = selectCmd.ExecuteReader();
                if (!reader.Read())
                {
                    Console.WriteLine($"Không tìm thấy sản phẩm có ProductId = {productId}.");
                    return;
                }

                productName = reader["ProductName"] != DBNull.Value ? Convert.ToString(reader["ProductName"]) ?? string.Empty : string.Empty;
                currentStock = reader["StockQuantity"] != DBNull.Value ? Convert.ToInt32(reader["StockQuantity"]) : 0;
            }

            Console.WriteLine($"Sản phẩm: [{productId}] {productName} | Tồn kho hiện tại: {currentStock}");
            Console.Write($"Nhập số lượng tồn kho mới (nhấn Enter để giữ nguyên {currentStock}): ");
            string? stockInput = Console.ReadLine()?.Trim();
            int newStock = string.IsNullOrEmpty(stockInput)
                ? currentStock
                : (int.TryParse(stockInput, out int parsedStock) ? parsedStock : -1);

            if (newStock < 0)
            {
                Console.WriteLine("Số lượng tồn kho không hợp lệ (phải >= 0).");
                return;
            }

            const string updateSql = "UPDATE Products SET StockQuantity = @Stock WHERE ProductId = @Id";
            using var updateCmd = new SqlCommand(updateSql, conn);
            updateCmd.Parameters.Add("@Stock", SqlDbType.Int).Value = newStock;
            updateCmd.Parameters.Add("@Id", SqlDbType.Int).Value = productId;

            int rowsAffected = updateCmd.ExecuteNonQuery();
            Console.WriteLine($"-> Số dòng cập nhật thành công (rowsAffected): {rowsAffected}");
            Console.WriteLine($"-> Tồn kho mới của '{productName}' là: {newStock}");
        }
    }
}
