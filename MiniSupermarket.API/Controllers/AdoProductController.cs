using System.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers
{
    // Tiết 2: Truy vấn sản phẩm siêu tốc bằng ADO.NET thuần (Connected Mode & Disconnected Mode)
    [Route("api/ado-products")]
    [ApiController]
    public class AdoProductController : ControllerBase
    {
        private readonly string _connectionString;

        public AdoProductController(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Chưa cấu hình chuỗi kết nối DefaultConnection.");
        }

        // 1. Connected Mode: Tra cứu sản phẩm theo mã vạch bằng SqlDataReader (< 100ms)
        // GET /api/ado-products/barcode/{barcode}
        [HttpGet("barcode/{barcode}")]
        public async Task<IActionResult> GetByBarcode(string barcode)
        {
            string cleanBarcode = (barcode ?? string.Empty).Trim();
            if (string.IsNullOrEmpty(cleanBarcode))
            {
                return BadRequest(new { message = "Vui lòng cung cấp mã vạch sản phẩm." });
            }

            const string sql = @"
                SELECT ProductId, Barcode, ProductName, Price, StockQuantity
                FROM Products
                WHERE Barcode = @Barcode";

            await using var conn = new SqlConnection(_connectionString);
            await using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.Add("@Barcode", SqlDbType.NVarChar, 50).Value = cleanBarcode;

            await conn.OpenAsync();
            await using var reader = await cmd.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                var dto = MapReaderToProductDto(reader);
                return Ok(dto);
            }

            return NotFound(new { message = $"Không tìm thấy sản phẩm có mã vạch: {barcode}" });
        }

        // 2. Disconnected Mode: Nạp danh sách sản phẩm vào DataTable qua SqlDataAdapter rồi đóng kết nối ngay
        // GET /api/ado-products/disconnected-cache
        [HttpGet("disconnected-cache")]
        public async Task<IActionResult> GetDisconnectedCache()
        {
            var dataTable = new DataTable();

            await using (var conn = new SqlConnection(_connectionString))
            {
                const string sql = @"
                    SELECT ProductId, Barcode, ProductName, Price, StockQuantity
                    FROM Products
                    ORDER BY ProductId";

                await using var cmd = new SqlCommand(sql, conn);
                using var adapter = new SqlDataAdapter(cmd);
                await conn.OpenAsync();
                adapter.Fill(dataTable);
            } // Kết nối SQL đã đóng hoàn toàn tại đây

            // Duyệt DataRow trong bộ nhớ RAM sau khi đã ngắt kết nối Database
            var products = new List<ProductLookupDto>(dataTable.Rows.Count);
            foreach (DataRow row in dataTable.Rows)
            {
                products.Add(new ProductLookupDto
                {
                    ProductId = row["ProductId"] != DBNull.Value ? Convert.ToInt32(row["ProductId"]) : 0,
                    Barcode = row["Barcode"] != DBNull.Value ? Convert.ToString(row["Barcode"]) ?? string.Empty : string.Empty,
                    ProductName = row["ProductName"] != DBNull.Value ? Convert.ToString(row["ProductName"]) ?? string.Empty : string.Empty,
                    Price = row["Price"] != DBNull.Value ? Convert.ToDecimal(row["Price"]) : 0m,
                    StockQuantity = row["StockQuantity"] != DBNull.Value ? Convert.ToInt32(row["StockQuantity"]) : 0
                });
            }

            return Ok(new
            {
                totalLoaded = products.Count,
                cachedAt = DateTime.Now,
                data = products
            });
        }

        // 3. Bài tập 2.1: Connected Mode lọc sản phẩm sắp hết hàng (StockQuantity <= @MinStock)
        // GET /api/ado-products/filter-stock?minStock=50
        [HttpGet("filter-stock")]
        public async Task<IActionResult> FilterLowStock([FromQuery] int minStock = 50)
        {
            const string sql = @"
                SELECT ProductId, Barcode, ProductName, Price, StockQuantity
                FROM Products
                WHERE StockQuantity <= @MinStock
                ORDER BY StockQuantity ASC, ProductId ASC";

            var result = new List<ProductLookupDto>();

            await using var conn = new SqlConnection(_connectionString);
            await using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.Add("@MinStock", SqlDbType.Int).Value = minStock;

            await conn.OpenAsync();
            await using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                result.Add(MapReaderToProductDto(reader));
            }

            return Ok(new
            {
                minStock,
                totalMatched = result.Count,
                data = result
            });
        }

        // 4. Bài tập 2.2: Disconnected Mode thống kê số lượng mặt hàng theo từng nhóm CategoryId
        // GET /api/ado-products/count-by-category
        [HttpGet("count-by-category")]
        public async Task<IActionResult> CountByCategory()
        {
            var dataTable = new DataTable();

            await using (var conn = new SqlConnection(_connectionString))
            {
                const string sql = @"
                    SELECT CategoryId, COUNT(*) AS Total
                    FROM Products
                    GROUP BY CategoryId
                    ORDER BY CategoryId";

                await using var cmd = new SqlCommand(sql, conn);
                using var adapter = new SqlDataAdapter(cmd);
                await conn.OpenAsync();
                adapter.Fill(dataTable);
            }

            var summary = new List<object>(dataTable.Rows.Count);
            foreach (DataRow row in dataTable.Rows)
            {
                int categoryId = row["CategoryId"] != DBNull.Value ? Convert.ToInt32(row["CategoryId"]) : 0;
                int total = row["Total"] != DBNull.Value ? Convert.ToInt32(row["Total"]) : 0;
                summary.Add(new { categoryId, total });
            }

            return Ok(new
            {
                totalCategories = summary.Count,
                data = summary
            });
        }

        private static ProductLookupDto MapReaderToProductDto(SqlDataReader reader) => new()
        {
            ProductId = reader["ProductId"] != DBNull.Value ? Convert.ToInt32(reader["ProductId"]) : 0,
            Barcode = reader["Barcode"] != DBNull.Value ? Convert.ToString(reader["Barcode"]) ?? string.Empty : string.Empty,
            ProductName = reader["ProductName"] != DBNull.Value ? Convert.ToString(reader["ProductName"]) ?? string.Empty : string.Empty,
            Price = reader["Price"] != DBNull.Value ? Convert.ToDecimal(reader["Price"]) : 0m,
            StockQuantity = reader["StockQuantity"] != DBNull.Value ? Convert.ToInt32(reader["StockQuantity"]) : 0
        };
    }
}
