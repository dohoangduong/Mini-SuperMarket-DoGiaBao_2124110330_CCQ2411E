-- =====================================================================================
-- BUỔI 5: STORED PROCEDURES BÁO CÁO DOANH THU & TOP SẢN PHẨM (T-SQL / SQL SERVER)
-- Database: DoGiaBaoMiniSupermarketDb_Buoi4
-- =====================================================================================

-- 1. Báo cáo tổng hợp doanh thu, số lượng hóa đơn và điểm tích lũy theo từng thu ngân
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
GO

-- 2. Bài tập 3.1: Báo cáo doanh thu theo thu ngân lọc theo khoảng thời gian (@FromDate -> @ToDate)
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
GO

-- 3. Bài tập 3.2: Thống kê Top 5 mặt hàng bán chạy nhất siêu thị (Join OrderDetails + Products)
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
GO
