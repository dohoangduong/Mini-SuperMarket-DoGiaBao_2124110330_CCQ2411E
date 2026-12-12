using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MiniSupermarket.API.Migrations
{
    /// <inheritdoc />
    public partial class Seed15RowsAllTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Customers",
                columns: new[] { "CustomerId", "Address", "CustomerName", "MembershipRank", "PhoneNumber", "RewardPoints" },
                values: new object[,]
                {
                    { 4, "Quận Bình Thạnh, TP. HCM", "Phạm Hồng Nhung", "Bạch Kim", "0988456789", 520 },
                    { 5, "Quận Phú Nhuận, TP. HCM", "Võ Thành Nam", "Bạc", "0909567890", 80 },
                    { 6, "Quận 5, TP. HCM", "Hoàng Minh Tuấn", "Vàng", "0912345678", 210 },
                    { 7, "Quận 7, TP. HCM", "Đặng Ngọc Lan", "Chuẩn", "0934567891", 25 },
                    { 8, "Quận 10, TP. HCM", "Bùi Quang Huy", "Bạc", "0978123456", 95 },
                    { 9, "TP. Thủ Đức, TP. HCM", "Ngô Thu Thảo", "Vàng", "0945678901", 180 },
                    { 10, "Quận Tân Bình, TP. HCM", "Lý Quốc Bảo", "Bạch Kim", "0967890123", 640 },
                    { 11, "Quận Tân Phú, TP. HCM", "Trương Mỹ Linh", "Chuẩn", "0903456782", 15 },
                    { 12, "Quận 4, TP. HCM", "Đinh Văn Phúc", "Bạc", "0919876543", 70 },
                    { 13, "Quận 6, TP. HCM", "Huỳnh Kim Ngân", "Vàng", "0987654321", 260 },
                    { 14, "Quận 8, TP. HCM", "Phan Tấn Tài", "Chuẩn", "0938112233", 30 },
                    { 15, "Quận Bình Tân, TP. HCM", "Vũ Hải Yến", "Bạch Kim", "0907223344", 480 }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "ProductId", "Barcode", "CategoryId", "Price", "ProductName", "StockQuantity" },
                values: new object[,]
                {
                    { 6, "8930000000006", 6, 125000m, "Gạo Thơm ST25 Túi 5kg", 30 },
                    { 7, "8930000000007", 7, 32000m, "Cá Nục Sốt Cà Ba Cô Gái 155g", 60 },
                    { 8, "8930000000008", 8, 65000m, "Chả Giò Rế Cầu Tre Gói 500g", 25 },
                    { 9, "8930000000009", 9, 58000m, "Cà Phê Hòa Tan G7 3in1 Hộp 18 Gói", 45 },
                    { 10, "8930000000010", 10, 24000m, "Bia Tiger Crystal Lon 330ml", 90 },
                    { 11, "8930000000011", 11, 115000m, "Dầu Gội Clear Bạc Hà 340g", 28 },
                    { 12, "8930000000012", 12, 145000m, "Nước Giặt OMO Matic Túi 2kg", 22 },
                    { 13, "8930000000013", 13, 28000m, "Khăn Giấy Lụa Pulppy Hộp 180 Tờ", 75 },
                    { 14, "8930000000014", 14, 245000m, "Tã Quần Huggies Dry Size L 38 Miếng", 18 },
                    { 15, "8930000000015", 15, 35000m, "Bộ 5 Bút Bi Thiên Long TL-027", 65 }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "UserId", "FullName", "IsActive", "Password", "Role", "Username" },
                values: new object[,]
                {
                    { 4, "Quản trị viên Ca tối", true, "123456", "Admin", "admin2" },
                    { 5, "Nguyễn Thị Mai", true, "123456", "Cashier", "cashier3" },
                    { 6, "Trần Văn Hùng", true, "123456", "Cashier", "cashier4" },
                    { 7, "Lê Thị Hồng", true, "123456", "Cashier", "cashier5" },
                    { 8, "Phạm Quốc Anh", true, "123456", "Cashier", "cashier6" },
                    { 9, "Võ Thị Bích Ngọc", true, "123456", "Cashier", "cashier7" },
                    { 10, "Hoàng Gia Khánh", true, "123456", "Cashier", "cashier8" },
                    { 11, "Đặng Thùy Trang", true, "123456", "Cashier", "cashier9" },
                    { 12, "Bùi Minh Đức", true, "123456", "Cashier", "cashier10" },
                    { 13, "Ngô Thanh Hà", true, "123456", "Cashier", "cashier11" },
                    { 14, "Lý Hoàng Long", true, "123456", "Cashier", "cashier12" },
                    { 15, "Trương Kiều Oanh", true, "123456", "Cashier", "cashier13" }
                });

            migrationBuilder.InsertData(
                table: "Orders",
                columns: new[] { "OrderId", "CustomerId", "OrderDate", "Status", "TotalAmount", "UserId" },
                values: new object[,]
                {
                    { 3, 3, new DateTime(2026, 12, 2, 9, 15, 0, 0, DateTimeKind.Unspecified), "Hoàn thành", 18000m, 4 },
                    { 4, 4, new DateTime(2026, 12, 3, 11, 20, 0, 0, DateTimeKind.Unspecified), "Hoàn thành", 112000m, 5 },
                    { 5, 5, new DateTime(2026, 12, 4, 15, 45, 0, 0, DateTimeKind.Unspecified), "Hoàn thành", 250000m, 6 },
                    { 6, 6, new DateTime(2026, 12, 5, 8, 30, 0, 0, DateTimeKind.Unspecified), "Hoàn thành", 96000m, 7 },
                    { 7, 7, new DateTime(2026, 12, 6, 16, 10, 0, 0, DateTimeKind.Unspecified), "Hoàn thành", 130000m, 8 },
                    { 8, 8, new DateTime(2026, 12, 7, 13, 0, 0, 0, DateTimeKind.Unspecified), "Hoàn thành", 116000m, 9 },
                    { 9, 9, new DateTime(2026, 12, 8, 17, 25, 0, 0, DateTimeKind.Unspecified), "Hoàn thành", 96000m, 10 },
                    { 10, 10, new DateTime(2026, 12, 9, 10, 50, 0, 0, DateTimeKind.Unspecified), "Hoàn thành", 115000m, 11 },
                    { 11, 11, new DateTime(2026, 12, 10, 12, 15, 0, 0, DateTimeKind.Unspecified), "Hoàn thành", 145000m, 12 },
                    { 12, 12, new DateTime(2026, 12, 10, 18, 40, 0, 0, DateTimeKind.Unspecified), "Hoàn thành", 84000m, 13 },
                    { 13, 13, new DateTime(2026, 12, 11, 9, 5, 0, 0, DateTimeKind.Unspecified), "Hoàn thành", 245000m, 14 },
                    { 14, 14, new DateTime(2026, 12, 11, 19, 20, 0, 0, DateTimeKind.Unspecified), "Hoàn thành", 70000m, 15 },
                    { 15, 15, new DateTime(2026, 12, 12, 8, 45, 0, 0, DateTimeKind.Unspecified), "Hoàn thành", 125000m, 1 }
                });

            migrationBuilder.InsertData(
                table: "OrderDetails",
                columns: new[] { "OrderDetailId", "OrderId", "ProductId", "Quantity", "UnitPrice" },
                values: new object[,]
                {
                    { 4, 3, 4, 4, 4500m },
                    { 5, 4, 5, 2, 56000m },
                    { 6, 5, 6, 2, 125000m },
                    { 7, 6, 7, 3, 32000m },
                    { 8, 7, 8, 2, 65000m },
                    { 9, 8, 9, 2, 58000m },
                    { 10, 9, 10, 4, 24000m },
                    { 11, 10, 11, 1, 115000m },
                    { 12, 11, 12, 1, 145000m },
                    { 13, 12, 13, 3, 28000m },
                    { 14, 13, 14, 1, 245000m },
                    { 15, 14, 15, 2, 35000m },
                    { 16, 15, 6, 1, 125000m }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 15);
        }
    }
}
