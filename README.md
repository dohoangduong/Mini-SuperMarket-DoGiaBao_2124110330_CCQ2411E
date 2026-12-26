# Mini-SuperMarket-DoGiaBao

- **Identifier:** `DoGiaBao_2124110330_CCQ2411E`
- **Student Name:** Do Gia Bao
- **Student ID:** `2124110330`
- **Class:** `CCQ2411E`

The **Mini Supermarket Management** system consists of a Backend RESTful Web API (`MiniSupermarket.API`), a Desktop Client (`MiniSupermarket.WinForms`), and an ADO.NET Practice Console Application (`Lab05_Tiet1_AdoNet`) built on **.NET 8.0**, integrating **SQL Server & Entity Framework Core 8 Code-First (`SupermarketDbContext`), Raw ADO.NET (`Microsoft.Data.SqlClient`), T-SQL Stored Procedures, ACID `SqlTransaction` POS Checkout & Order Cancellation, JWT Stateless Authentication, 3-Role RBAC (`Admin` / `Cashier` / `Warehouse`), and a Warm Commercial Retail Single-Form Shell (`FormMainShell`)**.

## Branch Structure

| Branch | Summary |
|---|---|
| `buoi-1` | Basic In-Memory CRUD API for `Categories` & `Customers` + WinForms Client |
| `buoi-2` | JWT Security (`AuthController`), Role-Based Authorization (`Admin`/`Cashier`), Data Annotations & `Users` |
| `buoi-3` | **SQL Server** & **EF Core 8 Code-First** integration (`SupermarketDbContext`, Migrations, `async/await`) |
| `buoi-4` | **Session 4:** 3-role RBAC, `ProductsController` / `OrdersController`, isolated database `DoGiaBaoMiniSupermarketDb_Buoi4`, `FormMainShell` Single-Form Shell with 6 embedded child forms |
| `buoi-5` | **Session 5:** Advanced **ADO.NET (`Microsoft.Data.SqlClient`)**, `Lab05_Tiet1_AdoNet` Console App, Connected/Disconnected lookup (`AdoProductController`), **T-SQL Stored Procedures** (`ReportsController`), and ACID **`SqlTransaction` POS Checkout & Order Cancellation** (`CheckoutController` + `FormQuickReport` integration) |
| `main` | Main branch synchronized with the latest complete release |

## Solution Structure

```text
Mini-SuperMarket-DoGiaBao/
├── Mini-SuperMarket-DoGiaBao.sln
├── README.md
├── Lab05_Tiet1_AdoNet/                 (Session 5 Console App: Exercises 1-4)
│   ├── Exercises/
│   │   ├── Bai1_DemSanPham_Scalar.cs
│   │   ├── Bai2_CapNhatTonKho_NonQuery.cs
│   │   ├── Bai3_DocDanhSach_DataReader.cs
│   │   └── Bai4_MoPhongRollback_Transaction.cs
│   └── Program.cs
├── MiniSupermarket.API/
│   ├── Controllers/
│   │   ├── AdoProductController.cs     (Session 5: Connected & Disconnected ADO.NET)
│   │   ├── AuthController.cs
│   │   ├── CategoriesController.cs
│   │   ├── CheckoutController.cs       (Session 5: ACID SqlTransaction Checkout & Cancel)
│   │   ├── CustomersController.cs
│   │   ├── OrdersController.cs
│   │   ├── ProductsController.cs
│   │   ├── ReportsController.cs        (Session 5: Stored Procedure Reports)
│   │   └── UsersController.cs
│   ├── Data/         (SupermarketDbContext.cs)
│   ├── Migrations/   (including Buoi5_AddAdoNetColumnsAndStoredProcedures)
│   ├── Models/       (Entities + ProductLookupDto, CashierRevenueDto, CheckoutDtos)
│   ├── SqlScripts/
│   │   └── Buoi5_StoredProcedures.sql
│   ├── appsettings.json
│   └── Program.cs
└── MiniSupermarket.WinForms/
    ├── Program.cs                      (Login -> MainShell lifecycle loop)
    ├── SessionManager.cs               (SessionManager + shared ApiClientService)
    ├── AppLanguage.cs                  (Bilingual VI / EN dictionary)
    ├── UiTheme.cs & RoundedControls.cs (Warm Commercial Retail UI system)
    ├── FormLogin
    ├── FormMainShell                   (Top Command Bar + MainContent shell)
    ├── FormPOS
    ├── FormProductManagement
    ├── FormCategoryManagement
    ├── FormCustomerManagement
    ├── FormUserManagement
    └── FormQuickReport                 (Daily KPIs, Shift Orders, Cashier Revenue & Cancel/Restock)
```

## Database & T-SQL Stored Procedures (Session 5)

- **Database:** `DoGiaBaoMiniSupermarketDb_Buoi4` on SQL Server LocalDB `(localdb)\MSSQLLocalDB`.
- **Tables:** `Users`, `Categories`, `Products`, `Customers`, `Orders` (`OrderCode`, `CashierUsername`, `TotalItems`, `TotalAmount`, `RewardPoints`, `Status`, `CustomerId`, `UserId`), `OrderDetails` (`OrderId`, `ProductId`, `Quantity`, `UnitPrice`, `LineTotal`).
- **Initialize / Upgrade Schema & Stored Procedures:**
  ```powershell
  dotnet ef database update --project MiniSupermarket.API
  ```
  (The T-SQL script is also saved at `MiniSupermarket.API/SqlScripts/Buoi5_StoredProcedures.sql`.)

### Stored Procedures

| Stored Procedure | Parameters | Description |
|---|---|---|
| `dbo.sp_GetRevenueByCashier` | None | Aggregates `TotalOrders`, `TotalRevenue`, and `TotalPointsAwarded` grouped by `CashierUsername` (`ORDER BY TotalRevenue DESC`). |
| `dbo.sp_GetRevenueByDateRange` | `@FromDate DATETIME`, `@ToDate DATETIME` | Filters `Orders` within the date range and aggregates revenue, order count, and awarded points per cashier. |
| `dbo.sp_GetTop5SellingProducts` | None | Joins `OrderDetails` and `Products` to return the top 5 best-selling products by total quantity sold and revenue. |

## API Endpoints

Base URL: `https://localhost:7123` (Swagger UI: `https://localhost:7123/swagger`)

### Session 5 — Raw ADO.NET, Stored Procedures & ACID Transactions

| Controller | Endpoint | ADO.NET Technique |
|---|---|---|
| `AdoProductController` | `GET /api/ado-products/barcode/{barcode}` | Connected Mode (`SqlDataReader` + `SqlParameter`, `< 100ms` lookup, `404` when missing) |
| `AdoProductController` | `GET /api/ado-products/disconnected-cache` | Disconnected Mode (`SqlDataAdapter.Fill(DataTable)`, connection closed before reading `DataRow`) |
| `AdoProductController` | `GET /api/ado-products/filter-stock?minStock=50` | Connected Mode (`SqlDataReader` filtering `StockQuantity <= @MinStock`) |
| `AdoProductController` | `GET /api/ado-products/count-by-category` | Disconnected Mode (`SqlDataAdapter` + `DataTable` grouping product counts by `CategoryId`) |
| `ReportsController` | `GET /api/reports/revenue-by-cashier` | `CommandType.StoredProcedure` -> `sp_GetRevenueByCashier` |
| `ReportsController` | `GET /api/reports/revenue-by-date-range?fromDate=...&toDate=...` | `CommandType.StoredProcedure` -> `sp_GetRevenueByDateRange` |
| `ReportsController` | `GET /api/reports/top5-selling-products` | `CommandType.StoredProcedure` -> `sp_GetTop5SellingProducts` |
| `CheckoutController` | `POST /api/checkout` | ACID `SqlTransaction`: inserts `Orders` (`OUTPUT INSERTED.OrderId`), checks stock, inserts `OrderDetails`, deducts `Products.StockQuantity`, adds `Customers.RewardPoints`, or rolls back completely on insufficient stock |
| `CheckoutController` | `DELETE /api/checkout/cancel/{orderId}` | ACID `SqlTransaction`: restores `Products.StockQuantity`, safely deducts `Customers.RewardPoints` (non-negative), deletes `OrderDetails` then `Orders` |

### Core EF Core & RBAC Endpoints (Sessions 1–4)

| Controller | Endpoint | Access |
|---|---|---|
| Auth | `POST /api/auth/login` -> `{ success, Token, Username, FullName, Role }` | Public |
| Users | `GET/POST /api/users`, `PUT /api/users/{id}/reset-password`, `PUT /api/users/{id}/toggle-lock` | `Admin` |
| Categories | `GET /api/categories` (all roles); `POST/PUT/DELETE /api/categories` | `Admin`, `Warehouse` |
| Customers | `GET/POST/PUT/DELETE /api/customers`, `GET /api/customers/phone/{phone}` | `Admin`, `Cashier` |
| Products | `GET /api/products`, `GET /api/products/barcode/{barcode}`; `POST/PUT/DELETE /api/products` | Read: All; Write: `Admin`, `Warehouse` |
| Orders | `POST /api/orders/checkout`, `GET /api/orders/quick-report?date=yyyy-MM-dd` | `Admin`, `Cashier` |

## RBAC: 3 Roles and Seeded Test Accounts (password `123456`)

| Role | Sample account | Accessible modules |
|---|---|---|
| `Admin` | `admin01` | Sales (POS), Products, Categories, Customers, Staff, Reports (including **Cancel & Restock**) |
| `Cashier` | `cashier01` | Sales (POS), Customers, Reports (Daily Shift Report & Cashier Revenue; Cancel & Restock locked) |
| `Warehouse` | `ware01` | Products, Categories |

## How to Run

```powershell
# 1. Run Lab 05 Console App (ADO.NET & SqlTransaction exercises)
dotnet run --project Lab05_Tiet1_AdoNet/Lab05_Tiet1_AdoNet.csproj

# 2. Run Backend API (https://localhost:7123)
dotnet run --project MiniSupermarket.API/MiniSupermarket.API.csproj --launch-profile https

# 3. Run WinForms Desktop Client
dotnet run --project MiniSupermarket.WinForms/MiniSupermarket.WinForms.csproj
```
