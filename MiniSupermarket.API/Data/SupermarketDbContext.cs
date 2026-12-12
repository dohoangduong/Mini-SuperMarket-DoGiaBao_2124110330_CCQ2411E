using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Data
{
    // DbContext đại diện cho phiên làm việc với cơ sở dữ liệu SQL Server (6 bảng cốt lõi)
    public class SupermarketDbContext : DbContext
    {
        public SupermarketDbContext(DbContextOptions<SupermarketDbContext> options) : base(options)
        {
        }

        // Khai báo 6 bảng dữ liệu ánh xạ từ Model
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderDetail> OrderDetails { get; set; }

        // Cấu hình quan hệ khóa ngoại và dữ liệu mồi ban đầu (Data Seeding)
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Tránh lỗi multiple cascade paths trên SQL Server
            modelBuilder.Entity<Order>()
                .HasOne(o => o.Customer)
                .WithMany()
                .HasForeignKey(o => o.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Order>()
                .HasOne(o => o.User)
                .WithMany()
                .HasForeignKey(o => o.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<OrderDetail>()
                .HasOne(od => od.Product)
                .WithMany()
                .HasForeignKey(od => od.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            // Nạp sẵn 15 nhóm hàng mẫu (ID 1 -> 15)
            modelBuilder.Entity<Category>().HasData(
                new Category { CategoryId = 1, CategoryName = "Bánh kẹo & Đồ ăn vặt", Description = "Snack, bánh quy, kẹo dẻo" },
                new Category { CategoryId = 2, CategoryName = "Nước giải khát & Trà", Description = "Nước ngọt, nước khoáng, trà" },
                new Category { CategoryId = 3, CategoryName = "Sữa & Sản phẩm từ sữa", Description = "Sữa tươi, sữa chua, phô mai" },
                new Category { CategoryId = 4, CategoryName = "Mì gói & Thực phẩm ăn liền", Description = "Mì ăn liền, phở khô, cháo gói" },
                new Category { CategoryId = 5, CategoryName = "Gia vị & Dầu ăn", Description = "Nước mắm, hạt nêm, dầu thực vật" },
                new Category { CategoryId = 6, CategoryName = "Gạo, Đậu & Ngũ cốc", Description = "Gạo thơm, đậu xanh, yến mạch, ngũ cốc" },
                new Category { CategoryId = 7, CategoryName = "Đồ hộp & Thực phẩm đóng gói", Description = "Cá hộp, thịt hộp, pate, xúc xích tiệt trùng" },
                new Category { CategoryId = 8, CategoryName = "Thực phẩm đông lạnh & Mát", Description = "Chả giò, há cảo, cá viên, kem" },
                new Category { CategoryId = 9, CategoryName = "Cà phê & Thức uống pha chế", Description = "Cà phê hòa tan, cacao, trà túi lọc" },
                new Category { CategoryId = 10, CategoryName = "Bia & Đồ uống có cồn", Description = "Bia lon, nước trái cây lên men" },
                new Category { CategoryId = 11, CategoryName = "Chăm sóc cá nhân", Description = "Dầu gội, sữa tắm, kem đánh răng, bàn chải" },
                new Category { CategoryId = 12, CategoryName = "Hóa phẩm tẩy rửa & Giặt giũ", Description = "Nước giặt, nước xả vải, nước rửa chén, lau sàn" },
                new Category { CategoryId = 13, CategoryName = "Giấy ăn & Đồ dùng gia đình", Description = "Khăn giấy, giấy vệ sinh, màng bọc thực phẩm" },
                new Category { CategoryId = 14, CategoryName = "Sản phẩm cho Mẹ & Bé", Description = "Tã bỉm, sữa bột, khăn ướt em bé" },
                new Category { CategoryId = 15, CategoryName = "Văn phòng phẩm & Tiện ích", Description = "Bút bi, tập vở, pin, băng keo, túi rác" }
            );

            // Nạp sẵn 5 sản phẩm mẫu gắn CategoryId 1 -> 5
            modelBuilder.Entity<Product>().HasData(
                new Product { ProductId = 1, Barcode = "8930001000011", ProductName = "Bánh Snack Khoai Tây Lays 95g", Price = 22000m, StockQuantity = 50, CategoryId = 1 },
                new Product { ProductId = 2, Barcode = "8930002000028", ProductName = "Nước Giải Khát Coca-Cola 330ml", Price = 10000m, StockQuantity = 120, CategoryId = 2 },
                new Product { ProductId = 3, Barcode = "8930003000035", ProductName = "Sữa Tươi Vinamilk Ít Đường 1L", Price = 34000m, StockQuantity = 40, CategoryId = 3 },
                new Product { ProductId = 4, Barcode = "8930004000042", ProductName = "Mì Ăn Liền Hảo Hảo Tôm Chua Cay", Price = 4500m, StockQuantity = 200, CategoryId = 4 },
                new Product { ProductId = 5, Barcode = "8930005000059", ProductName = "Dầu Ăn Thực Vật Neptune 1L", Price = 56000m, StockQuantity = 35, CategoryId = 5 }
            );

            // Nạp sẵn 3 khách hàng mẫu
            modelBuilder.Entity<Customer>().HasData(
                new Customer { CustomerId = 1, CustomerName = "Nguyễn Văn A", PhoneNumber = "0901122334", Address = "Quận 1, TP. HCM", MembershipRank = "Vàng", RewardPoints = 150 },
                new Customer { CustomerId = 2, CustomerName = "Trần Thị B", PhoneNumber = "0918877665", Address = "Quận 3, TP. HCM", MembershipRank = "Bạc", RewardPoints = 50 },
                new Customer { CustomerId = 3, CustomerName = "Lê Văn C", PhoneNumber = "0983344556", Address = "Quận Gò Vấp, TP. HCM", MembershipRank = "Chuẩn", RewardPoints = 10 }
            );

            // Nạp sẵn 3 tài khoản người dùng mẫu
            modelBuilder.Entity<User>().HasData(
                new User { UserId = 1, Username = "admin", Password = "123456", FullName = "Quản trị viên hệ thống", Role = "Admin", IsActive = true },
                new User { UserId = 2, Username = "cashier", Password = "123456", FullName = "Nhân viên Thu ngân 1", Role = "Cashier", IsActive = true },
                new User { UserId = 3, Username = "cashier2", Password = "123456", FullName = "Nhân viên Thu ngân 2", Role = "Cashier", IsActive = true }
            );

            // Nạp sẵn 2 hóa đơn mẫu (dùng ngày cố định để không cảnh báo dynamic seed)
            modelBuilder.Entity<Order>().HasData(
                new Order { OrderId = 1, OrderDate = new DateTime(2026, 12, 1, 10, 0, 0), TotalAmount = 64000m, Status = "Hoàn thành", CustomerId = 1, UserId = 2 },
                new Order { OrderId = 2, OrderDate = new DateTime(2026, 12, 1, 14, 30, 0), TotalAmount = 34000m, Status = "Hoàn thành", CustomerId = 2, UserId = 3 }
            );

            // Nạp sẵn 3 chi tiết hóa đơn mẫu
            modelBuilder.Entity<OrderDetail>().HasData(
                new OrderDetail { OrderDetailId = 1, OrderId = 1, ProductId = 1, Quantity = 2, UnitPrice = 22000m },
                new OrderDetail { OrderDetailId = 2, OrderId = 1, ProductId = 2, Quantity = 2, UnitPrice = 10000m },
                new OrderDetail { OrderDetailId = 3, OrderId = 2, ProductId = 3, Quantity = 1, UnitPrice = 34000m }
            );
        }
    }
}
