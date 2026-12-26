using System.Data;
using Microsoft.Data.SqlClient;

namespace Lab05_Tiet1_AdoNet.Exercises
{
    // Bài 4 (Tiết 4): Kiểm chứng tính nguyên tử (Atomicity - ACID) với SqlTransaction & Rollback()
    public static class Bai4_MoPhongRollback_Transaction
    {
        public static void Run(string connString)
        {
            Console.WriteLine("--- [BÀI 4 - TIẾT 4] MÔ PHỎNG GIAO DỊCH LỖI & ROLLBACK (ACID) ---");

            const int targetProductId = 1;
            const int deductQty = 5;

            using var conn = new SqlConnection(connString);
            conn.Open();

            int stockBefore = GetStockQuantity(conn, null, targetProductId);
            Console.WriteLine($"[Trước giao dịch] Tồn kho sản phẩm ID = {targetProductId}: {stockBefore}");

            using SqlTransaction transaction = conn.BeginTransaction();
            try
            {
                // Bước 1: Trừ tồn kho sản phẩm ID = 1 bên trong giao dịch
                const string deductSql = "UPDATE Products SET StockQuantity = StockQuantity - @Qty WHERE ProductId = @Id";
                using (var deductCmd = new SqlCommand(deductSql, conn, transaction))
                {
                    deductCmd.Parameters.Add("@Qty", SqlDbType.Int).Value = deductQty;
                    deductCmd.Parameters.Add("@Id", SqlDbType.Int).Value = targetProductId;
                    deductCmd.ExecuteNonQuery();
                }

                int stockInTx = GetStockQuantity(conn, transaction, targetProductId);
                Console.WriteLine($"[Bước 1 - Trong Transaction] Đã trừ tạm {deductQty} đơn vị -> Tồn tạm thời: {stockInTx}");

                // Bước 2: Cố tình ném ngoại lệ để mô phỏng sự cố giữa chừng (ví dụ lỗi ghi chi tiết hóa đơn)
                Console.WriteLine("[Bước 2] Đang ghi chi tiết hóa đơn... Phát sinh sự cố bất ngờ!");
                throw new InvalidOperationException("Mô phỏng sự cố lỗi hệ thống ở bước 2 khiến giao dịch bị gián đoạn!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Catch] Bắt được lỗi: {ex.Message}");
                transaction.Rollback();
                Console.WriteLine("[Rollback] Đã gọi transaction.Rollback() để hoàn tác toàn bộ thay đổi!");
            }

            int stockAfter = GetStockQuantity(conn, null, targetProductId);
            Console.WriteLine($"[Sau Rollback] Tồn kho sản phẩm ID = {targetProductId}: {stockAfter}");
            Console.WriteLine(stockBefore == stockAfter
                ? "=> KIỂM CHỨNG THÀNH CÔNG: Tồn kho được bảo toàn nguyên vẹn 100% (Atomicity)!"
                : "=> CẢNH BÁO: Dữ liệu tồn kho bị sai lệch!");
        }

        private static int GetStockQuantity(SqlConnection conn, SqlTransaction? tx, int productId)
        {
            const string sql = "SELECT StockQuantity FROM Products WHERE ProductId = @Id";
            using var cmd = new SqlCommand(sql, conn, tx);
            cmd.Parameters.Add("@Id", SqlDbType.Int).Value = productId;
            object? val = cmd.ExecuteScalar();
            return (val != null && val != DBNull.Value) ? Convert.ToInt32(val) : 0;
        }
    }
}
