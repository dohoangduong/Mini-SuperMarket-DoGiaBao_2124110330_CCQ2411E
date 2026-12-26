namespace MiniSupermarket.API.Models
{
    // DTO gọn nhẹ phục vụ tra cứu nhanh sản phẩm bằng ADO.NET (Tiết 2)
    public class ProductLookupDto
    {
        public int ProductId { get; set; }
        public string Barcode { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
    }
}
