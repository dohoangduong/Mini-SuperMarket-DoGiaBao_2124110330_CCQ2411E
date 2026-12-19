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

            // 1. Nạp sẵn 15 nhóm hàng mẫu (ID 1 -> 15)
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

            // 2. Nạp sẵn 15 sản phẩm mẫu gắn CategoryId 1 -> 15
            modelBuilder.Entity<Product>().HasData(
                new Product { ProductId = 1, Barcode = "8930001000011", ProductName = "Bánh Snack Khoai Tây Lays 95g", Price = 22000m, StockQuantity = 50, CategoryId = 1 },
                new Product { ProductId = 2, Barcode = "8930002000028", ProductName = "Nước Giải Khát Coca-Cola 330ml", Price = 10000m, StockQuantity = 120, CategoryId = 2 },
                new Product { ProductId = 3, Barcode = "8930003000035", ProductName = "Sữa Tươi Vinamilk Ít Đường 1L", Price = 34000m, StockQuantity = 40, CategoryId = 3 },
                new Product { ProductId = 4, Barcode = "8930004000042", ProductName = "Mì Ăn Liền Hảo Hảo Tôm Chua Cay", Price = 4500m, StockQuantity = 200, CategoryId = 4 },
                new Product { ProductId = 5, Barcode = "8930005000059", ProductName = "Dầu Ăn Thực Vật Neptune 1L", Price = 56000m, StockQuantity = 35, CategoryId = 5 },
                new Product { ProductId = 6, Barcode = "8930000000006", ProductName = "Gạo Thơm ST25 Túi 5kg", Price = 125000m, StockQuantity = 30, CategoryId = 6 },
                new Product { ProductId = 7, Barcode = "8930000000007", ProductName = "Cá Nục Sốt Cà Ba Cô Gái 155g", Price = 32000m, StockQuantity = 60, CategoryId = 7 },
                new Product { ProductId = 8, Barcode = "8930000000008", ProductName = "Chả Giò Rế Cầu Tre Gói 500g", Price = 65000m, StockQuantity = 25, CategoryId = 8 },
                new Product { ProductId = 9, Barcode = "8930000000009", ProductName = "Cà Phê Hòa Tan G7 3in1 Hộp 18 Gói", Price = 58000m, StockQuantity = 45, CategoryId = 9 },
                new Product { ProductId = 10, Barcode = "8930000000010", ProductName = "Bia Tiger Crystal Lon 330ml", Price = 24000m, StockQuantity = 90, CategoryId = 10 },
                new Product { ProductId = 11, Barcode = "8930000000011", ProductName = "Dầu Gội Clear Bạc Hà 340g", Price = 115000m, StockQuantity = 28, CategoryId = 11 },
                new Product { ProductId = 12, Barcode = "8930000000012", ProductName = "Nước Giặt OMO Matic Túi 2kg", Price = 145000m, StockQuantity = 22, CategoryId = 12 },
                new Product { ProductId = 13, Barcode = "8930000000013", ProductName = "Khăn Giấy Lụa Pulppy Hộp 180 Tờ", Price = 28000m, StockQuantity = 75, CategoryId = 13 },
                new Product { ProductId = 14, Barcode = "8930000000014", ProductName = "Tã Quần Huggies Dry Size L 38 Miếng", Price = 245000m, StockQuantity = 18, CategoryId = 14 },
                new Product { ProductId = 15, Barcode = "8930000000015", ProductName = "Bộ 5 Bút Bi Thiên Long TL-027", Price = 35000m, StockQuantity = 65, CategoryId = 15 }
            );

            // 3. Nạp sẵn 15 khách hàng mẫu (ID 1 -> 15) - Địa chỉ hành chính 2 cấp mới tại TP. Hồ Chí Minh
            modelBuilder.Entity<Customer>().HasData(
                new Customer { CustomerId = 1, CustomerName = "Nguyễn Văn A", PhoneNumber = "0901122334", Address = "Phường Sài Gòn, TP. Hồ Chí Minh", MembershipRank = "Vàng", RewardPoints = 150 },
                new Customer { CustomerId = 2, CustomerName = "Trần Thị B", PhoneNumber = "0918877665", Address = "Phường Xuân Hòa, TP. Hồ Chí Minh", MembershipRank = "Bạc", RewardPoints = 50 },
                new Customer { CustomerId = 3, CustomerName = "Lê Văn C", PhoneNumber = "0983344556", Address = "Phường Hạnh Thông, TP. Hồ Chí Minh", MembershipRank = "Chuẩn", RewardPoints = 10 },
                new Customer { CustomerId = 4, CustomerName = "Phạm Hồng Nhung", PhoneNumber = "0988456789", Address = "Phường Gia Định, TP. Hồ Chí Minh", MembershipRank = "Bạch Kim", RewardPoints = 520 },
                new Customer { CustomerId = 5, CustomerName = "Võ Thành Nam", PhoneNumber = "0909567890", Address = "Phường Cầu Kiệu, TP. Hồ Chí Minh", MembershipRank = "Bạc", RewardPoints = 80 },
                new Customer { CustomerId = 6, CustomerName = "Hoàng Minh Tuấn", PhoneNumber = "0912345678", Address = "Phường Chợ Lớn, TP. Hồ Chí Minh", MembershipRank = "Vàng", RewardPoints = 210 },
                new Customer { CustomerId = 7, CustomerName = "Đặng Ngọc Lan", PhoneNumber = "0934567891", Address = "Phường Tân Hưng, TP. Hồ Chí Minh", MembershipRank = "Chuẩn", RewardPoints = 25 },
                new Customer { CustomerId = 8, CustomerName = "Bùi Quang Huy", PhoneNumber = "0978123456", Address = "Phường Diên Hồng, TP. Hồ Chí Minh", MembershipRank = "Bạc", RewardPoints = 95 },
                new Customer { CustomerId = 9, CustomerName = "Ngô Thu Thảo", PhoneNumber = "0945678901", Address = "Phường Phước Long, TP. Hồ Chí Minh", MembershipRank = "Vàng", RewardPoints = 180 },
                new Customer { CustomerId = 10, CustomerName = "Lý Quốc Bảo", PhoneNumber = "0967890123", Address = "Phường Tân Sơn Nhất, TP. Hồ Chí Minh", MembershipRank = "Bạch Kim", RewardPoints = 640 },
                new Customer { CustomerId = 11, CustomerName = "Trương Mỹ Linh", PhoneNumber = "0903456782", Address = "Phường Phú Thọ Hòa, TP. Hồ Chí Minh", MembershipRank = "Chuẩn", RewardPoints = 15 },
                new Customer { CustomerId = 12, CustomerName = "Đinh Văn Phúc", PhoneNumber = "0919876543", Address = "Phường Xóm Chiếu, TP. Hồ Chí Minh", MembershipRank = "Bạc", RewardPoints = 70 },
                new Customer { CustomerId = 13, CustomerName = "Huỳnh Kim Ngân", PhoneNumber = "0987654321", Address = "Phường Bình Tây, TP. Hồ Chí Minh", MembershipRank = "Vàng", RewardPoints = 260 },
                new Customer { CustomerId = 14, CustomerName = "Phan Tấn Tài", PhoneNumber = "0938112233", Address = "Phường Chánh Hưng, TP. Hồ Chí Minh", MembershipRank = "Chuẩn", RewardPoints = 30 },
                new Customer { CustomerId = 15, CustomerName = "Vũ Hải Yến", PhoneNumber = "0907223344", Address = "Phường An Lạc, TP. Hồ Chí Minh", MembershipRank = "Bạch Kim", RewardPoints = 480 }
            );

            // 4. Nạp sẵn 15 tài khoản người dùng mẫu (ID 1 -> 15)
            modelBuilder.Entity<User>().HasData(
                new User { UserId = 1, Username = "admin01", Password = "123456", FullName = "Nguyễn Quản Trị", Role = "Admin", IsActive = true },
                new User { UserId = 2, Username = "admin02", Password = "123456", FullName = "Trần Giám Đốc", Role = "Admin", IsActive = true },
                new User { UserId = 3, Username = "cashier01", Password = "123456", FullName = "Lê Thu Ngân", Role = "Cashier", IsActive = true },
                new User { UserId = 4, Username = "cashier02", Password = "123456", FullName = "Phạm Bán Hàng", Role = "Cashier", IsActive = true },
                new User { UserId = 5, Username = "cashier03", Password = "123456", FullName = "Hoàng Thu Ngân", Role = "Cashier", IsActive = true },
                new User { UserId = 6, Username = "cashier04", Password = "123456", FullName = "Vũ Thị Quầy", Role = "Cashier", IsActive = true },
                new User { UserId = 7, Username = "cashier05", Password = "123456", FullName = "Đỗ Bán Lẻ", Role = "Cashier", IsActive = true },
                new User { UserId = 8, Username = "ware01", Password = "123456", FullName = "Ngô Quản Kho", Role = "Warehouse", IsActive = true },
                new User { UserId = 9, Username = "ware02", Password = "123456", FullName = "Bùi Kiểm Kê", Role = "Warehouse", IsActive = true },
                new User { UserId = 10, Username = "ware03", Password = "123456", FullName = "Dương Thủ Kho", Role = "Warehouse", IsActive = true },
                new User { UserId = 11, Username = "ware04", Password = "123456", FullName = "Lý Nhập Hàng", Role = "Warehouse", IsActive = true },
                new User { UserId = 12, Username = "admin_backup", Password = "123456", FullName = "Đặng Hỗ Trợ", Role = "Admin", IsActive = true },
                new User { UserId = 13, Username = "cashier06", Password = "123456", FullName = "Hồ Ca Chiều", Role = "Cashier", IsActive = true },
                new User { UserId = 14, Username = "ware05", Password = "123456", FullName = "Trương Vận Chuyển", Role = "Warehouse", IsActive = true },
                new User { UserId = 15, Username = "supervisor", Password = "123456", FullName = "Mai Giám Sát", Role = "Admin", IsActive = true }
            );

            // 5. Nạp sẵn 15 hóa đơn mẫu (ngày cố định từ 2026-12-01 đến 2026-12-12)
            modelBuilder.Entity<Order>().HasData(
                new Order { OrderId = 1, OrderDate = new DateTime(2026, 12, 1, 10, 0, 0), TotalAmount = 64000m, Status = "Hoàn thành", CustomerId = 1, UserId = 2 },
                new Order { OrderId = 2, OrderDate = new DateTime(2026, 12, 1, 14, 30, 0), TotalAmount = 34000m, Status = "Hoàn thành", CustomerId = 2, UserId = 3 },
                new Order { OrderId = 3, OrderDate = new DateTime(2026, 12, 2, 9, 15, 0), TotalAmount = 18000m, Status = "Hoàn thành", CustomerId = 3, UserId = 4 },
                new Order { OrderId = 4, OrderDate = new DateTime(2026, 12, 3, 11, 20, 0), TotalAmount = 112000m, Status = "Hoàn thành", CustomerId = 4, UserId = 5 },
                new Order { OrderId = 5, OrderDate = new DateTime(2026, 12, 4, 15, 45, 0), TotalAmount = 250000m, Status = "Hoàn thành", CustomerId = 5, UserId = 6 },
                new Order { OrderId = 6, OrderDate = new DateTime(2026, 12, 5, 8, 30, 0), TotalAmount = 96000m, Status = "Hoàn thành", CustomerId = 6, UserId = 7 },
                new Order { OrderId = 7, OrderDate = new DateTime(2026, 12, 6, 16, 10, 0), TotalAmount = 130000m, Status = "Hoàn thành", CustomerId = 7, UserId = 8 },
                new Order { OrderId = 8, OrderDate = new DateTime(2026, 12, 7, 13, 0, 0), TotalAmount = 116000m, Status = "Hoàn thành", CustomerId = 8, UserId = 9 },
                new Order { OrderId = 9, OrderDate = new DateTime(2026, 12, 8, 17, 25, 0), TotalAmount = 96000m, Status = "Hoàn thành", CustomerId = 9, UserId = 10 },
                new Order { OrderId = 10, OrderDate = new DateTime(2026, 12, 9, 10, 50, 0), TotalAmount = 115000m, Status = "Hoàn thành", CustomerId = 10, UserId = 11 },
                new Order { OrderId = 11, OrderDate = new DateTime(2026, 12, 10, 12, 15, 0), TotalAmount = 145000m, Status = "Hoàn thành", CustomerId = 11, UserId = 12 },
                new Order { OrderId = 12, OrderDate = new DateTime(2026, 12, 10, 18, 40, 0), TotalAmount = 84000m, Status = "Hoàn thành", CustomerId = 12, UserId = 13 },
                new Order { OrderId = 13, OrderDate = new DateTime(2026, 12, 11, 9, 5, 0), TotalAmount = 245000m, Status = "Hoàn thành", CustomerId = 13, UserId = 14 },
                new Order { OrderId = 14, OrderDate = new DateTime(2026, 12, 11, 19, 20, 0), TotalAmount = 70000m, Status = "Hoàn thành", CustomerId = 14, UserId = 15 },
                new Order { OrderId = 15, OrderDate = new DateTime(2026, 12, 12, 8, 45, 0), TotalAmount = 125000m, Status = "Hoàn thành", CustomerId = 15, UserId = 1 }
            );

            // 6. Nạp sẵn 16 chi tiết hóa đơn mẫu (khớp đầy đủ 15 hóa đơn và 15 sản phẩm)
            modelBuilder.Entity<OrderDetail>().HasData(
                new OrderDetail { OrderDetailId = 1, OrderId = 1, ProductId = 1, Quantity = 2, UnitPrice = 22000m },
                new OrderDetail { OrderDetailId = 2, OrderId = 1, ProductId = 2, Quantity = 2, UnitPrice = 10000m },
                new OrderDetail { OrderDetailId = 3, OrderId = 2, ProductId = 3, Quantity = 1, UnitPrice = 34000m },
                new OrderDetail { OrderDetailId = 4, OrderId = 3, ProductId = 4, Quantity = 4, UnitPrice = 4500m },
                new OrderDetail { OrderDetailId = 5, OrderId = 4, ProductId = 5, Quantity = 2, UnitPrice = 56000m },
                new OrderDetail { OrderDetailId = 6, OrderId = 5, ProductId = 6, Quantity = 2, UnitPrice = 125000m },
                new OrderDetail { OrderDetailId = 7, OrderId = 6, ProductId = 7, Quantity = 3, UnitPrice = 32000m },
                new OrderDetail { OrderDetailId = 8, OrderId = 7, ProductId = 8, Quantity = 2, UnitPrice = 65000m },
                new OrderDetail { OrderDetailId = 9, OrderId = 8, ProductId = 9, Quantity = 2, UnitPrice = 58000m },
                new OrderDetail { OrderDetailId = 10, OrderId = 9, ProductId = 10, Quantity = 4, UnitPrice = 24000m },
                new OrderDetail { OrderDetailId = 11, OrderId = 10, ProductId = 11, Quantity = 1, UnitPrice = 115000m },
                new OrderDetail { OrderDetailId = 12, OrderId = 11, ProductId = 12, Quantity = 1, UnitPrice = 145000m },
                new OrderDetail { OrderDetailId = 13, OrderId = 12, ProductId = 13, Quantity = 3, UnitPrice = 28000m },
                new OrderDetail { OrderDetailId = 14, OrderId = 13, ProductId = 14, Quantity = 1, UnitPrice = 245000m },
                new OrderDetail { OrderDetailId = 15, OrderId = 14, ProductId = 15, Quantity = 2, UnitPrice = 35000m },
                new OrderDetail { OrderDetailId = 16, OrderId = 15, ProductId = 6, Quantity = 1, UnitPrice = 125000m }
            );
        }
    }
}
