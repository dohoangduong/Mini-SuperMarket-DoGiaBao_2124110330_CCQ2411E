using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MiniSupermarket.API.Migrations
{
    /// <inheritdoc />
    public partial class Buoi5_AddAdoNetColumnsAndStoredProcedures : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CashierUsername",
                table: "Orders",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "OrderCode",
                table: "Orders",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "RewardPoints",
                table: "Orders",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "TotalItems",
                table: "Orders",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<decimal>(
                name: "LineTotal",
                table: "OrderDetails",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 1,
                column: "LineTotal",
                value: 44000m);

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 2,
                column: "LineTotal",
                value: 20000m);

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 3,
                column: "LineTotal",
                value: 34000m);

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 4,
                column: "LineTotal",
                value: 18000m);

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 5,
                column: "LineTotal",
                value: 112000m);

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 6,
                column: "LineTotal",
                value: 250000m);

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 7,
                column: "LineTotal",
                value: 96000m);

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 8,
                column: "LineTotal",
                value: 130000m);

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 9,
                column: "LineTotal",
                value: 116000m);

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 10,
                column: "LineTotal",
                value: 96000m);

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 11,
                column: "LineTotal",
                value: 115000m);

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 12,
                column: "LineTotal",
                value: 145000m);

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 13,
                column: "LineTotal",
                value: 84000m);

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 14,
                column: "LineTotal",
                value: 245000m);

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 15,
                column: "LineTotal",
                value: 70000m);

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 16,
                column: "LineTotal",
                value: 125000m);

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 1,
                columns: new[] { "CashierUsername", "OrderCode", "RewardPoints", "TotalItems", "UserId" },
                values: new object[] { "cashier01", "HD-20261201-0001", 6, 4, 3 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 2,
                columns: new[] { "CashierUsername", "OrderCode", "RewardPoints", "TotalItems", "UserId" },
                values: new object[] { "cashier02", "HD-20261201-0002", 3, 1, 4 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 3,
                columns: new[] { "CashierUsername", "OrderCode", "RewardPoints", "TotalItems", "UserId" },
                values: new object[] { "cashier03", "HD-20261202-0003", 1, 4, 5 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 4,
                columns: new[] { "CashierUsername", "OrderCode", "RewardPoints", "TotalItems", "UserId" },
                values: new object[] { "cashier04", "HD-20261203-0004", 11, 2, 6 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 5,
                columns: new[] { "CashierUsername", "OrderCode", "RewardPoints", "TotalItems", "UserId" },
                values: new object[] { "cashier05", "HD-20261204-0005", 25, 2, 7 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 6,
                columns: new[] { "CashierUsername", "OrderCode", "RewardPoints", "TotalItems", "UserId" },
                values: new object[] { "cashier01", "HD-20261205-0006", 9, 3, 3 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 7,
                columns: new[] { "CashierUsername", "OrderCode", "RewardPoints", "TotalItems", "UserId" },
                values: new object[] { "cashier02", "HD-20261206-0007", 13, 2, 4 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 8,
                columns: new[] { "CashierUsername", "OrderCode", "RewardPoints", "TotalItems", "UserId" },
                values: new object[] { "cashier03", "HD-20261207-0008", 11, 2, 5 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 9,
                columns: new[] { "CashierUsername", "OrderCode", "RewardPoints", "TotalItems", "UserId" },
                values: new object[] { "cashier04", "HD-20261208-0009", 9, 4, 6 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 10,
                columns: new[] { "CashierUsername", "OrderCode", "RewardPoints", "TotalItems", "UserId" },
                values: new object[] { "cashier05", "HD-20261209-0010", 11, 1, 7 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 11,
                columns: new[] { "CashierUsername", "OrderCode", "RewardPoints", "TotalItems", "UserId" },
                values: new object[] { "cashier01", "HD-20261210-0011", 14, 1, 3 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 12,
                columns: new[] { "CashierUsername", "OrderCode", "RewardPoints", "TotalItems", "UserId" },
                values: new object[] { "cashier02", "HD-20261210-0012", 8, 3, 4 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 13,
                columns: new[] { "CashierUsername", "OrderCode", "RewardPoints", "TotalItems", "UserId" },
                values: new object[] { "cashier03", "HD-20261211-0013", 24, 1, 5 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 14,
                columns: new[] { "CashierUsername", "OrderCode", "RewardPoints", "TotalItems", "UserId" },
                values: new object[] { "cashier04", "HD-20261211-0014", 7, 2, 6 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 15,
                columns: new[] { "CashierUsername", "OrderCode", "RewardPoints", "TotalItems", "UserId" },
                values: new object[] { "cashier05", "HD-20261212-0015", 12, 1, 7 });

            // Backfill dữ liệu cho bất kỳ đơn hàng phát sinh thêm nào (OrderId > 15) trước Buổi 5
            migrationBuilder.Sql(@"
                UPDATE dbo.OrderDetails
                SET LineTotal = Quantity * UnitPrice
                WHERE LineTotal = 0;

                UPDATE o
                SET
                    o.CashierUsername = ISNULL(NULLIF(o.CashierUsername, N''), ISNULL(u.Username, N'cashier01')),
                    o.OrderCode = CASE
                        WHEN o.OrderCode = N'' THEN N'HD-' + FORMAT(o.OrderDate, 'yyyyMMdd') + N'-' + RIGHT(N'0000' + CAST(o.OrderId AS NVARCHAR(10)), 4)
                        ELSE o.OrderCode
                    END,
                    o.TotalItems = CASE
                        WHEN o.TotalItems = 0 THEN ISNULL((SELECT SUM(od.Quantity) FROM dbo.OrderDetails od WHERE od.OrderId = o.OrderId), 0)
                        ELSE o.TotalItems
                    END,
                    o.RewardPoints = CASE
                        WHEN o.RewardPoints = 0 THEN CAST(o.TotalAmount / 10000 AS INT)
                        ELSE o.RewardPoints
                    END
                FROM dbo.Orders o
                LEFT JOIN dbo.Users u ON o.UserId = u.UserId;
            ");

            // Khởi tạo 3 Stored Procedures báo cáo doanh thu Buổi 5
            migrationBuilder.Sql(@"
                CREATE OR ALTER PROCEDURE dbo.sp_GetRevenueByCashier
                AS
                BEGIN
                    SET NOCOUNT ON;

                    SELECT
                        ISNULL(NULLIF(o.CashierUsername, N''), ISNULL(u.Username, N'unknown')) AS CashierUsername,
                        COUNT(o.OrderId) AS TotalOrders,
                        ISNULL(SUM(o.TotalAmount), 0) AS TotalRevenue,
                        ISNULL(SUM(o.RewardPoints), 0) AS TotalPointsAwarded
                    FROM dbo.Orders o
                    LEFT JOIN dbo.Users u ON o.UserId = u.UserId
                    GROUP BY ISNULL(NULLIF(o.CashierUsername, N''), ISNULL(u.Username, N'unknown'))
                    ORDER BY TotalRevenue DESC;
                END
            ");

            migrationBuilder.Sql(@"
                CREATE OR ALTER PROCEDURE dbo.sp_GetRevenueByDateRange
                    @FromDate DATETIME,
                    @ToDate DATETIME
                AS
                BEGIN
                    SET NOCOUNT ON;

                    SELECT
                        ISNULL(NULLIF(o.CashierUsername, N''), ISNULL(u.Username, N'unknown')) AS CashierUsername,
                        COUNT(o.OrderId) AS TotalOrders,
                        ISNULL(SUM(o.TotalAmount), 0) AS TotalRevenue,
                        ISNULL(SUM(o.RewardPoints), 0) AS TotalPointsAwarded
                    FROM dbo.Orders o
                    LEFT JOIN dbo.Users u ON o.UserId = u.UserId
                    WHERE o.OrderDate >= @FromDate AND o.OrderDate <= @ToDate
                    GROUP BY ISNULL(NULLIF(o.CashierUsername, N''), ISNULL(u.Username, N'unknown'))
                    ORDER BY TotalRevenue DESC;
                END
            ");

            migrationBuilder.Sql(@"
                CREATE OR ALTER PROCEDURE dbo.sp_GetTop5SellingProducts
                AS
                BEGIN
                    SET NOCOUNT ON;

                    SELECT TOP 5
                        p.ProductId,
                        p.Barcode,
                        p.ProductName,
                        ISNULL(SUM(od.Quantity), 0) AS TotalQuantitySold,
                        ISNULL(SUM(CASE WHEN od.LineTotal > 0 THEN od.LineTotal ELSE od.Quantity * od.UnitPrice END), 0) AS TotalRevenue
                    FROM dbo.OrderDetails od
                    INNER JOIN dbo.Products p ON od.ProductId = p.ProductId
                    GROUP BY p.ProductId, p.Barcode, p.ProductName
                    ORDER BY TotalQuantitySold DESC, TotalRevenue DESC;
                END
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                DROP PROCEDURE IF EXISTS dbo.sp_GetTop5SellingProducts;
                DROP PROCEDURE IF EXISTS dbo.sp_GetRevenueByDateRange;
                DROP PROCEDURE IF EXISTS dbo.sp_GetRevenueByCashier;
            ");

            migrationBuilder.DropColumn(
                name: "CashierUsername",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "OrderCode",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "RewardPoints",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "TotalItems",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "LineTotal",
                table: "OrderDetails");

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 1,
                column: "UserId",
                value: 2);

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 2,
                column: "UserId",
                value: 3);

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 3,
                column: "UserId",
                value: 4);

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 4,
                column: "UserId",
                value: 5);

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 5,
                column: "UserId",
                value: 6);

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 6,
                column: "UserId",
                value: 7);

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 7,
                column: "UserId",
                value: 8);

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 8,
                column: "UserId",
                value: 9);

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 9,
                column: "UserId",
                value: 10);

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 10,
                column: "UserId",
                value: 11);

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 11,
                column: "UserId",
                value: 12);

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 12,
                column: "UserId",
                value: 13);

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 13,
                column: "UserId",
                value: 14);

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 14,
                column: "UserId",
                value: 15);

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 15,
                column: "UserId",
                value: 1);
        }
    }
}
