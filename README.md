# Mini-SuperMarket-DoGiaBao

- **Identifier:** `DoGiaBao_2124110330_CCQ2411E`
- **Student Name:** Do Gia Bao
- **Student ID:** `2124110330`
- **Class:** `CCQ2411E`

The **Mini Supermarket Management** system consists of a Backend RESTful Web API (`MiniSupermarket.API`) and a Desktop Client (`MiniSupermarket.WinForms`) built on **.NET 8.0**, integrating **SQL Server & Entity Framework Core 8 Code-First (`SupermarketDbContext`), JWT Stateless Authentication, 3-role Role-Based Access Control (`Admin` / `Cashier` / `Warehouse`), a POS checkout flow with stock control and loyalty points, and a Single-Form Shell (`FormMainShell`) client**.

## Branch Structure

| Branch | Summary |
|---|---|
| `buoi-1` | Basic In-Memory CRUD API for `Categories` & `Customers` + WinForms Client |
| `buoi-2` | JWT Security (`AuthController`), Role-Based Authorization (`Admin`/`Cashier`), Data Annotations & `Users` |
| `buoi-3` | **SQL Server** & **EF Core 8 Code-First** integration (`SupermarketDbContext`, Migrations, `async/await`) |
| `buoi-4` | **Session 4:** 3-role RBAC, `ProductsController` / `OrdersController`, isolated database `DoGiaBaoMiniSupermarketDb_Buoi4`, `FormMainShell` Single-Form Shell with 6 embedded child forms |
| `main` | Main branch synchronized with the latest complete release |

## Solution Structure

```text
Mini-SuperMarket-DoGiaBao/
├── Mini-SuperMarket-DoGiaBao.sln
├── README.md
├── MiniSupermarket.API/
│   ├── Controllers/  (Auth, Categories, Customers, Users, Products, Orders)
│   ├── Data/         (SupermarketDbContext.cs)
│   ├── Migrations/
│   ├── Models/       (Category, Customer, Order, OrderDetail, Product, User)
│   ├── appsettings.json
│   └── Program.cs
└── MiniSupermarket.WinForms/
    ├── Program.cs                      (Login -> MainShell lifecycle loop)
    ├── SessionManager.cs               (SessionManager + shared ApiClientService)
    ├── FormLogin
    ├── FormMainShell                   (Sidebar + TopHeader + MainContent shell)
    ├── FormPOS
    ├── FormProductManagement
    ├── FormCategoryManagement
    ├── FormCustomerManagement
    ├── FormUserManagement
    └── FormQuickReport
```

## Database (Session 4 isolation)

- **Database:** `DoGiaBaoMiniSupermarketDb_Buoi4` (SQL Server LocalDB `(localdb)\MSSQLLocalDB`), fully separated from the Session 3 database `DoGiaBaoMiniSupermarketDb`.
- 6 tables (`Users`, `Categories`, `Products`, `Customers`, `Orders`, `OrderDetails`) seeded with 15 rows each (16 `OrderDetails`).
- Initialize: `dotnet ef database update --project MiniSupermarket.API`

## WinForms Architecture: `FormMainShell` (Single-Form Shell)

- **Lifecycle (`Program.cs`):** `FormLogin` (modal) -> `FormMainShell`. Closing the shell exits the application; **Logout** clears `SessionManager` and returns to `FormLogin`, so no background process is left behind.
- **`SessionManager`:** `JwtToken`, `CurrentUsername`, `CurrentFullName`, `CurrentRole`, `Clear()`.
- **`ApiClientService`:** one shared `HttpClient` (`https://localhost:7123/api/`) that always sets `Authorization: Bearer {JwtToken}` (header removed when the token is empty).
- **Layout:** `panelSidebar` (Dock Left, 230px, dark navy) + `panelTopHeader` (Dock Top, 60px, title and signed-in user info) + `panelMainContent` (Dock Fill). The control Z-order is `panelMainContent` -> `panelTopHeader` -> `panelSidebar`, so the sidebar always takes the full left height.
- **`OpenChildForm(...)`:** closes the active child, highlights the selected menu button, and embeds the new child (`TopLevel = false`, `FormBorderStyle = None`, `Dock = Fill`) into `panelMainContent`.
- **Sidebar menu:** a `FlowLayoutPanel`, so hidden buttons collapse and the remaining ones move to the top.
- **Defense-in-Depth:** menu visibility by role, plus direct `CurrentRole` checks inside `btnReports_Click` / `btnUserManage_Click`, `FormQuickReport`, and server-side `[Authorize(Roles = ...)]`.

### 6 Dynamic Child Forms

| Child Form | Purpose | Main API routes |
|---|---|---|
| `FormPOS` | Barcode scanning, cart, loyalty customer lookup, cash change, checkout (shortcuts `F9`, `F2`, `F3`, `Esc`) | `GET products/barcode/{barcode}`, `GET customers/phone/{phone}`, `POST orders/checkout` |
| `FormProductManagement` | Product CRUD with search and category filter | `GET/POST/PUT/DELETE products` |
| `FormCategoryManagement` | Category CRUD | `GET/POST/PUT/DELETE categories` |
| `FormCustomerManagement` | Customer CRUD and search | `GET/POST/PUT/DELETE customers` |
| `FormUserManagement` | List/create users, reset password to `123456`, lock/unlock | `GET/POST users`, `PUT users/{id}/reset-password`, `PUT users/{id}/toggle-lock` |
| `FormQuickReport` | Daily KPI cards: total orders, revenue, best seller | `GET orders/quick-report?date=yyyy-MM-dd` |

## RBAC: 3 Roles and Seeded Test Accounts (password `123456`)

| Role | Sample account | Sidebar menu | Default screen |
|---|---|---|---|
| `Admin` | `admin01` | POS, Categories, Products, Customers, Revenue Report, User Management (all 6) | `FormCategoryManagement` |
| `Cashier` | `cashier01` | POS, Customers | `FormPOS` |
| `Warehouse` | `ware01` | Categories, Products | `FormProductManagement` |

Seeded accounts (`UserId` 1-15): `admin01`, `admin02`, `cashier01`-`cashier05`, `ware01`-`ware04`, `admin_backup`, `cashier06`, `ware05`, `supervisor`.

## API Endpoints

Base URL: `https://localhost:7123` (Swagger UI: `https://localhost:7123/swagger`)

| Controller | Endpoint | Access |
|---|---|---|
| Auth | `POST /api/auth/login` -> `{ success, Token, Username, FullName, Role }` (`401` invalid, `403` locked account) | Public |
| Users | `GET/POST /api/users`, `GET /api/users/{id}`, `GET /api/users/search`, `PUT/DELETE /api/users/{id}`, `PUT /api/users/{id}/reset-password`, `PUT /api/users/{id}/toggle-lock` | `Admin` |
| Categories | `GET /api/categories[/{id}|/search]` | Any signed-in user |
| Categories | `POST`, `PUT`, `DELETE /api/categories[/{id}]` (`400` if category still has products) | `Admin`, `Warehouse` |
| Customers | all operations, plus `GET /api/customers/phone/{phone}` | `Admin`, `Cashier` |
| Products | `GET /api/products?search=&categoryId=`, `GET /api/products/{id}`, `GET /api/products/barcode/{barcode}` | Any signed-in user |
| Products | `POST`, `PUT`, `DELETE /api/products[/{id}]` (`409` duplicate barcode, `400` if used in orders) | `Admin`, `Warehouse` |
| Orders | `POST /api/orders/checkout` (transactional, stock check, loyalty points) | `Admin`, `Cashier` |
| Orders | `GET /api/orders/quick-report?date=yyyy-MM-dd` -> `{ TotalOrders, TotalRevenue, BestSeller }` | `Admin` |

## How to Run Backend API & WinForms Client Together

```powershell
# Terminal 1 - Backend API (https://localhost:7123)
dotnet run --project MiniSupermarket.API/MiniSupermarket.API.csproj --launch-profile https

# Terminal 2 - WinForms client (starts at FormLogin)
dotnet run --project MiniSupermarket.WinForms/MiniSupermarket.WinForms.csproj
```

In Visual Studio 2022, set **Multiple startup projects** (`MiniSupermarket.API` and `MiniSupermarket.WinForms`, both **Start**) and press **F5**. Trust the dev certificate first with `dotnet dev-certs https --trust`.
