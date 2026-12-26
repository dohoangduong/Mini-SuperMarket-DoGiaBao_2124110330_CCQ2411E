using Microsoft.Data.SqlClient;

namespace Lab05_Tiet1_AdoNet.Exercises
{
    // Bài 1 (Tiết 1): Sử dụng ExecuteScalar() đọc giá trị đơn và kiểm tra DBNull.Value
    public static class Bai1_DemSanPham_Scalar
    {
        public static void Run(string connString)
        {
            Console.WriteLine("--- [BÀI 1] ĐẾM TỔNG SỐ SẢN PHẨM BẰNG EXECUTESCALAR() ---");

            const string countSql = "SELECT COUNT(*) FROM Products";
            const string sumStockSql = "SELECT SUM(StockQuantity) FROM Products";

            using var conn = new SqlConnection(connString);
            conn.Open();

            using (var countCmd = new SqlCommand(countSql, conn))
            {
                object? countResult = countCmd.ExecuteScalar();
                int totalProducts = (countResult != null && countResult != DBNull.Value)
                    ? Convert.ToInt32(countResult)
                    : 0;

                Console.WriteLine($"-> Tổng số mặt hàng đang kinh doanh : {totalProducts:N0} sản phẩm");
            }

            using (var sumCmd = new SqlCommand(sumStockSql, conn))
            {
                object? sumResult = sumCmd.ExecuteScalar();
                int totalStockUnits = (sumResult != null && sumResult != DBNull.Value)
                    ? Convert.ToInt32(sumResult)
                    : 0;

                Console.WriteLine($"-> Tổng số đơn vị hàng tồn trong kho: {totalStockUnits:N0} đơn vị");
            }
        }
    }
}
