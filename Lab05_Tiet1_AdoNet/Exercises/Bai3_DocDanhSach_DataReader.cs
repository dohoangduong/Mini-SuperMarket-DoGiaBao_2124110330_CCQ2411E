using Microsoft.Data.SqlClient;

namespace Lab05_Tiet1_AdoNet.Exercises
{
    // Bài 3 (Tiết 1): Sử dụng SqlDataReader đọc tuần tự tốc độ cao (Forward-only, Read-only)
    public static class Bai3_DocDanhSach_DataReader
    {
        public static void Run(string connString)
        {
            Console.WriteLine("--- [BÀI 3] DANH SÁCH SẢN PHẨM ĐỌC BẰNG SQLDATAREADER ---");

            const string sql = @"
                SELECT ProductId, Barcode, ProductName, Price, StockQuantity, CategoryId
                FROM Products
                ORDER BY ProductId";

            using var conn = new SqlConnection(connString);
            using var cmd = new SqlCommand(sql, conn);
            conn.Open();

            using SqlDataReader reader = cmd.ExecuteReader();

            Console.WriteLine($"{"ID",-4} | {"Mã vạch",-15} | {"Tên sản phẩm",-38} | {"Đơn giá",12} | {"Tồn kho",8} | {"Nhóm",4}");
            Console.WriteLine(new string('-', 95));

            int rowCount = 0;
            while (reader.Read())
            {
                int id = reader["ProductId"] != DBNull.Value ? Convert.ToInt32(reader["ProductId"]) : 0;
                string barcode = reader["Barcode"] != DBNull.Value ? Convert.ToString(reader["Barcode"]) ?? string.Empty : string.Empty;
                string name = reader["ProductName"] != DBNull.Value ? Convert.ToString(reader["ProductName"]) ?? string.Empty : string.Empty;
                decimal price = reader["Price"] != DBNull.Value ? Convert.ToDecimal(reader["Price"]) : 0m;
                int stock = reader["StockQuantity"] != DBNull.Value ? Convert.ToInt32(reader["StockQuantity"]) : 0;
                int categoryId = reader["CategoryId"] != DBNull.Value ? Convert.ToInt32(reader["CategoryId"]) : 0;

                if (name.Length > 38)
                {
                    name = name[..35] + "...";
                }

                Console.WriteLine($"{id,-4} | {barcode,-15} | {name,-38} | {price,10:N0} đ | {stock,8:N0} | {categoryId,4}");
                rowCount++;
            }

            Console.WriteLine(new string('-', 95));
            Console.WriteLine($"-> Đã duyệt tổng cộng {rowCount} sản phẩm qua luồng SqlDataReader.");
        }
    }
}
