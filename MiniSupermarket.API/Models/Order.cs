using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace MiniSupermarket.API.Models
{
    // Lớp biểu diễn thực thể Hóa đơn bán hàng trong siêu thị mini
    [Table("Orders")]
    public class Order
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int OrderId { get; set; }

        [StringLength(50)]
        public string OrderCode { get; set; } = string.Empty;

        public DateTime OrderDate { get; set; } = DateTime.Now;

        [StringLength(50)]
        public string CashierUsername { get; set; } = string.Empty;

        public int TotalItems { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; }

        public int RewardPoints { get; set; }

        [StringLength(50)]
        public string Status { get; set; } = "Hoàn thành";

        // Khóa ngoại tùy chọn tới Khách hàng (Khách vãng lai có thể null)
        public int? CustomerId { get; set; }

        [ForeignKey("CustomerId")]
        public virtual Customer? Customer { get; set; }

        // Khóa ngoại tới Nhân viên lập hóa đơn
        public int UserId { get; set; }

        [ForeignKey("UserId")]
        public virtual User? User { get; set; }

        [JsonIgnore]
        public virtual ICollection<OrderDetail>? OrderDetails { get; set; }
    }
}
