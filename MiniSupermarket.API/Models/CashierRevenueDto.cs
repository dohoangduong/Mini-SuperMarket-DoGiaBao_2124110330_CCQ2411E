namespace MiniSupermarket.API.Models
{
    // DTO hứng kết quả thống kê doanh thu theo thu ngân từ Stored Procedure (Tiết 3)
    public class CashierRevenueDto
    {
        public string CashierUsername { get; set; } = string.Empty;
        public int TotalOrders { get; set; }
        public decimal TotalRevenue { get; set; }
        public int TotalPointsAwarded { get; set; }
    }
}
