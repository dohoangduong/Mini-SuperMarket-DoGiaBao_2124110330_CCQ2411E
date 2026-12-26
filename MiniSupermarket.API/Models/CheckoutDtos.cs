namespace MiniSupermarket.API.Models
{
    // DTO dòng sản phẩm trong giỏ thanh toán POS bằng ADO.NET SqlTransaction (Tiết 5)
    public class CartItemCheckoutDto
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }

    // DTO yêu cầu thanh toán POS chuẩn ACID (Tiết 5)
    public class CheckoutRequestDto
    {
        public string CashierUsername { get; set; } = string.Empty;
        public int? CustomerId { get; set; }
        public List<CartItemCheckoutDto> Items { get; set; } = new();
    }
}
