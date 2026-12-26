using System.Text;
using System.Text.Json;
using Lab05_Tiet1_AdoNet.Exercises;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

string connString = ResolveConnectionString();

while (true)
{
    Console.WriteLine();
    Console.WriteLine("======================================================================");
    Console.WriteLine("   LAB 05 - TIẾT 1 & TIẾT 4: THỰC HÀNH ADO.NET & SQL TRANSACTION");
    Console.WriteLine("======================================================================");
    Console.WriteLine("  1. Bài 1 - Đếm tổng số mặt hàng trong kho (ExecuteScalar)");
    Console.WriteLine("  2. Bài 2 - Cập nhật tồn kho an toàn (ExecuteNonQuery + SqlParameter)");
    Console.WriteLine("  3. Bài 3 - Đọc danh sách sản phẩm nhanh (SqlDataReader)");
    Console.WriteLine("  4. Bài 4 - Mô phỏng Rollback giao dịch ACID (SqlTransaction)");
    Console.WriteLine("  0. Thoát chương trình");
    Console.WriteLine("----------------------------------------------------------------------");
    Console.Write("Chọn bài tập (0-4): ");

    string? choice = Console.ReadLine()?.Trim();
    Console.WriteLine();

    switch (choice)
    {
        case "1":
            Bai1_DemSanPham_Scalar.Run(connString);
            break;
        case "2":
            Bai2_CapNhatTonKho_NonQuery.Run(connString);
            break;
        case "3":
            Bai3_DocDanhSach_DataReader.Run(connString);
            break;
        case "4":
            Bai4_MoPhongRollback_Transaction.Run(connString);
            break;
        case "0":
            Console.WriteLine("Đã kết thúc chương trình thực hành Lab 05.");
            return;
        default:
            Console.WriteLine("Lựa chọn không hợp lệ. Vui lòng nhập số từ 0 đến 4.");
            break;
    }
}

static string ResolveConnectionString()
{
    const string fallback = "Server=(localdb)\\MSSQLLocalDB;Database=DoGiaBaoMiniSupermarketDb_Buoi4;Trusted_Connection=True;TrustServerCertificate=True;";

    string[] candidates =
    [
        Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "MiniSupermarket.API", "appsettings.json"),
        Path.Combine(Directory.GetCurrentDirectory(), "MiniSupermarket.API", "appsettings.json"),
        Path.Combine(Directory.GetCurrentDirectory(), "..", "MiniSupermarket.API", "appsettings.json")
    ];

    foreach (string candidate in candidates)
    {
        string fullPath = Path.GetFullPath(candidate);
        if (!File.Exists(fullPath)) continue;

        try
        {
            using var doc = JsonDocument.Parse(File.ReadAllText(fullPath));
            if (doc.RootElement.TryGetProperty("ConnectionStrings", out var csElem) &&
                csElem.TryGetProperty("DefaultConnection", out var defaultConn))
            {
                string? value = defaultConn.GetString();
                if (!string.IsNullOrWhiteSpace(value)) return value;
            }
        }
        catch
        {
            // Dùng chuỗi kết nối mặc định nếu không đọc được file JSON
        }
    }

    return fallback;
}
