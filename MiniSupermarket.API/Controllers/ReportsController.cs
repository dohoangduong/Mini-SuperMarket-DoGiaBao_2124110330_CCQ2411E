using System.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers
{
    // Tiết 3: Thực thi Stored Procedures trong SQL Server bằng ADO.NET (CommandType.StoredProcedure)
    [Route("api/[controller]")]
    [ApiController]
    public class ReportsController : ControllerBase
    {
        private readonly string _connectionString;

        public ReportsController(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Chưa cấu hình chuỗi kết nối DefaultConnection.");
        }

        // 1. Báo cáo tổng hợp doanh thu theo thu ngân: gọi sp_GetRevenueByCashier
        // GET /api/reports/revenue-by-cashier
        [HttpGet("revenue-by-cashier")]
        public async Task<IActionResult> GetRevenueByCashier()
        {
            var data = new List<CashierRevenueDto>();

            await using var conn = new SqlConnection(_connectionString);
            await using var cmd = new SqlCommand("dbo.sp_GetRevenueByCashier", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            await conn.OpenAsync();
            await using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                data.Add(MapCashierRevenue(reader));
            }

            return Ok(new
            {
                success = true,
                generatedAt = DateTime.Now,
                totalCashiers = data.Count,
                grandTotalRevenue = data.Sum(x => x.TotalRevenue),
                data
            });
        }

        // 2. Bài tập 3.1: Báo cáo doanh thu theo khoảng ngày: gọi sp_GetRevenueByDateRange
        // GET /api/reports/revenue-by-date-range?fromDate=2026-12-01&toDate=2026-12-31
        [HttpGet("revenue-by-date-range")]
        public async Task<IActionResult> GetRevenueByDateRange([FromQuery] DateTime? fromDate, [FromQuery] DateTime? toDate)
        {
            DateTime start = fromDate ?? new DateTime(2026, 12, 1);
            DateTime rawEnd = toDate ?? DateTime.Now;
            DateTime end = rawEnd.TimeOfDay == TimeSpan.Zero
                ? rawEnd.Date.AddDays(1).AddSeconds(-1)
                : rawEnd;

            if (start > end)
            {
                return BadRequest(new { success = false, message = "Ngày bắt đầu (fromDate) không được lớn hơn ngày kết thúc (toDate)!" });
            }

            var data = new List<CashierRevenueDto>();

            await using var conn = new SqlConnection(_connectionString);
            await using var cmd = new SqlCommand("dbo.sp_GetRevenueByDateRange", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.Add("@FromDate", SqlDbType.DateTime).Value = start;
            cmd.Parameters.Add("@ToDate", SqlDbType.DateTime).Value = end;

            await conn.OpenAsync();
            await using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                data.Add(MapCashierRevenue(reader));
            }

            return Ok(new
            {
                success = true,
                fromDate = start,
                toDate = end,
                totalCashiers = data.Count,
                grandTotalRevenue = data.Sum(x => x.TotalRevenue),
                data
            });
        }

        // 3. Bài tập 3.2: Top 5 sản phẩm bán chạy nhất: gọi sp_GetTop5SellingProducts
        // GET /api/reports/top5-selling-products
        [HttpGet("top5-selling-products")]
        public async Task<IActionResult> GetTop5SellingProducts()
        {
            var data = new List<object>();

            await using var conn = new SqlConnection(_connectionString);
            await using var cmd = new SqlCommand("dbo.sp_GetTop5SellingProducts", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            await conn.OpenAsync();
            await using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                int productId = reader["ProductId"] != DBNull.Value ? Convert.ToInt32(reader["ProductId"]) : 0;
                string barcode = reader["Barcode"] != DBNull.Value ? Convert.ToString(reader["Barcode"]) ?? string.Empty : string.Empty;
                string productName = reader["ProductName"] != DBNull.Value ? Convert.ToString(reader["ProductName"]) ?? string.Empty : string.Empty;
                int totalQuantitySold = reader["TotalQuantitySold"] != DBNull.Value ? Convert.ToInt32(reader["TotalQuantitySold"]) : 0;
                decimal totalRevenue = reader["TotalRevenue"] != DBNull.Value ? Convert.ToDecimal(reader["TotalRevenue"]) : 0m;

                data.Add(new
                {
                    productId,
                    barcode,
                    productName,
                    totalQuantitySold,
                    totalRevenue
                });
            }

            return Ok(new
            {
                success = true,
                generatedAt = DateTime.Now,
                count = data.Count,
                data
            });
        }

        private static CashierRevenueDto MapCashierRevenue(SqlDataReader reader) => new()
        {
            CashierUsername = reader["CashierUsername"] != DBNull.Value ? Convert.ToString(reader["CashierUsername"]) ?? string.Empty : string.Empty,
            TotalOrders = reader["TotalOrders"] != DBNull.Value ? Convert.ToInt32(reader["TotalOrders"]) : 0,
            TotalRevenue = reader["TotalRevenue"] != DBNull.Value ? Convert.ToDecimal(reader["TotalRevenue"]) : 0m,
            TotalPointsAwarded = reader["TotalPointsAwarded"] != DBNull.Value ? Convert.ToInt32(reader["TotalPointsAwarded"]) : 0
        };
    }
}
