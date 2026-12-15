# Mini-SuperMarket-DoGiaBao

- **Identifier:** `DoGiaBao_2124110330_CCQ2411E`
- **Student Name:** Do Gia Bao
- **Student ID:** `2124110330`
- **Class:** `CCQ2411E`

The **Mini Supermarket Management** system consists of a Backend RESTful Web API (`MiniSupermarket.API`) and a Desktop Client (`MiniSupermarket.WinForms`) built on **.NET 8.0**, integrating **SQL Server & Entity Framework Core 8 Code-First (`SupermarketDbContext`), JWT Stateless Authentication, Role-Based Access Control (`Admin` / `Cashier`), Data Annotations Validation, and a User Management module (`Users`) synchronized with `AuthController`**.

## Branch Structure

| Branch | Summary |
|---|---|
| `buoi-1` | Basic In-Memory CRUD API for `Categories` & `Customers` + WinForms Client |
| `buoi-2` | JWT Security (`AuthController`), Role-Based Authorization (`Admin`/`Cashier`), Data Annotations & `Users` |
| `buoi-3` | **SQL Server** & **EF Core 8 Code-First** integration (`SupermarketDbContext`, Migrations, `async/await`) |
| `main` | Main branch synchronized with the latest complete release |

## Solution Structure

```text
Mini-SuperMarket-DoGiaBao/
├── Mini-SuperMarket-DoGiaBao.sln
├── .gitignore
├── README.md
├── MiniSupermarket.API/
│   ├── Controllers/
│   │   ├── AuthController.cs
│   │   ├── CategoriesController.cs
│   │   ├── CustomersController.cs
│   │   └── UsersController.cs
│   ├── Data/
│   │   └── SupermarketDbContext.cs
│   ├── Migrations/
│   │   ├── InitialCreateDatabase
│   │   └── AddOrdersAndSeed15Categories
│   ├── Models/
│   │   ├── Category.cs
│   │   ├── Customer.cs
│   │   ├── Order.cs
│   │   ├── OrderDetail.cs
│   │   ├── Product.cs
│   │   └── User.cs
│   ├── Properties/
│   │   └── launchSettings.json
│   ├── appsettings.json
│   └── Program.cs
└── MiniSupermarket.WinForms/
    ├── SessionManager.cs
    ├── FormLogin.cs / FormLogin.Designer.cs
    ├── FormMain.cs / FormMain.Designer.cs
    ├── FormCategoryManagement.cs / FormCategoryManagement.Designer.cs
    ├── FormCustomerManagement.cs / FormCustomerManagement.Designer.cs
    ├── FormUserManagement.cs / FormUserManagement.Designer.cs
    └── Program.cs
```

## SQL Server & EF Core Migrations

- **Database:** `DoGiaBaoMiniSupermarketDb` (automatically created via EF Core Code-First with all **6 core tables**: `Users`, `Categories`, `Products`, `Customers`, `Orders`, `OrderDetails`, along with seeded sample data: **15 categories**, `5` products, `3` customers, `3` user accounts, `2` orders, and `3` order details).
- **Connection String templates in `MiniSupermarket.API/appsettings.json`:**
  - **Personal machine (Windows Authentication / LocalDB):**
    ```json
    "ConnectionStrings": {
      "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=DoGiaBaoMiniSupermarketDb;Trusted_Connection=True;TrustServerCertificate=True;"
    }
    ```
  - **Lab machine (SQL Server Authentication `sa`):**
    ```json
    "ConnectionStrings": {
      "DefaultConnection": "Server=.;Database=DoGiaBaoMiniSupermarketDb;User Id=sa;Password=123456;MultipleActiveResultSets=true;TrustServerCertificate=True"
    }
    ```
- **Initialize / Update Database:**
  - Package Manager Console (Visual Studio): `Update-Database`
  - .NET CLI: `dotnet ef database update --project MiniSupermarket.API`

## JWT Security & Test Accounts (Seeded `Users`)

- **JWT Bearer Authentication:** All business endpoints (`Categories`, `Customers`, `Users`) require the `Authorization: Bearer <token>` header (signed with `HS256`, 2-hour expiration). Swagger UI (`https://localhost:7123/swagger`) provides an **Authorize** button to paste `Bearer <token>` for direct testing.
- **Seeded Accounts in SQL Server (`POST /api/auth/login`):**

| ID | Username | Password | Full Name | Role | Status | Permissions |
|---|---|---|---|---|---|---|
| `1` | `admin` | `123456` | System Administrator | `Admin` | Active | Full access: Categories, Admin Dashboard, POS, Customers, **User Management** |
| `2` | `cashier` | `123456` | Cashier Staff 1 | `Cashier` | Active | View/Search/Create/Update Categories & Customers, Cashier POS (Category/Customer deletion and User Management restricted) |
| `3` | `cashier2` | `123456` | Cashier Staff 2 | `Cashier` | Active | Same as `cashier` |

## API Endpoints

Base URL (HTTPS Development): `https://localhost:7123` (Swagger UI: `https://localhost:7123/swagger`)

### 1. Authentication (`AuthController`)
| Method | Endpoint | Access | Description |
|---|---|---|---|
| `POST` | `/api/auth/login` | Public | Queries the `Users` table in SQL Server; returns `200 OK` `{ success, token, role }`, `401` on invalid credentials, `403` if `IsActive == false` |

### 2. Categories Module (`CategoriesController` — `[Authorize]`)
| Method | Endpoint | Access | Description |
|---|---|---|---|
| `GET` | `/api/categories` | `Admin`, `Cashier` | Retrieve all categories from SQL Server (`15` seeded records) |
| `GET` | `/api/categories/{id}` | `Admin`, `Cashier` | Retrieve category details by ID (`404` if not found) |
| `GET` | `/api/categories/search?keyword=...` | `Admin`, `Cashier` | Search categories by name (`400` if keyword is empty) |
| `POST` | `/api/categories` | `Admin`, `Cashier` | Create a new category (`400` if name is empty, returns `201 Created`) |
| `PUT` | `/api/categories/{id}` | `Admin`, `Cashier` | Update a category by ID (`204 NoContent` / `404 NotFound`) |
| `DELETE` | `/api/categories/{id}` | **`Admin`** | Delete a category by ID (`403 Forbidden` for `Cashier`, `204 NoContent` for `Admin`) |
| `GET` | `/api/categories/admin-dashboard` | `Admin` | Verify Admin role access (`403 Forbidden` for `Cashier`) |
| `GET` | `/api/categories/staff-pos` | `Admin`, `Cashier` | Verify Cashier POS screen access |

### 3. Customers Module (`CustomersController` — `[Authorize(Roles = "Admin,Cashier")]`)
| Method | Endpoint | Access | Description |
|---|---|---|---|
| `GET` | `/api/customers` | `Admin`, `Cashier` | Retrieve all customers from SQL Server (`3` seeded records) |
| `GET` | `/api/customers/{id}` | `Admin`, `Cashier` | Retrieve customer details by ID (`404` if not found) |
| `GET` | `/api/customers/search?keyword=...` | `Admin`, `Cashier` | Search by name or phone number (`400` if keyword is empty) |
| `POST` | `/api/customers` | `Admin`, `Cashier` | Create a new customer (`400` on Data Annotations validation failure, `409 Conflict` on duplicate phone number, `201 Created`) |
| `PUT` | `/api/customers/{id}` | `Admin`, `Cashier` | Update all 5 customer fields (`204 NoContent` / `404 NotFound`) |
| `DELETE` | `/api/customers/{id}` | **`Admin`** | Delete a customer by ID (`403 Forbidden` for `Cashier`, `204 NoContent` for `Admin`) |

### 4. User Management Module (`UsersController` — `[Authorize(Roles = "Admin")]`)
| Method | Endpoint | Access | Description |
|---|---|---|---|
| `GET` | `/api/users` | **`Admin`** | Retrieve all users (`UserResponseDto`, `Password` hidden) |
| `GET` | `/api/users/{id}` | **`Admin`** | Retrieve user details by ID (`404` if not found) |
| `GET` | `/api/users/search?keyword=...` | **`Admin`** | Search by `Username` or `FullName` (`400` if keyword is empty) |
| `POST` | `/api/users` | **`Admin`** | Create a new user (`400` on invalid Validation/Role, `409 Conflict` on duplicate `Username`, `201 Created`) |
| `PUT` | `/api/users/{id}` | **`Admin`** | Update `FullName`, `Role`, `IsActive` (`Password` is only updated when a password of >= 6 characters is provided) |
| `DELETE` | `/api/users/{id}` | **`Admin`** | Delete a user (`400 BadRequest` if attempting to delete the default `admin` or the currently signed-in account) |

## WinForms Client (`SessionManager`, `FormLogin` & UI Authorization)

- **`SessionManager` & `ApiClientService`:** Store shared `JwtToken` and `CurrentRole` across forms, automatically attaching the `Authorization: Bearer <token>` header to all HTTP requests.
- **`FormLogin`:** Default startup form (`Program.cs`), authenticating via `POST /api/auth/login` before opening `FormMain` (supports a **Logout** button to switch between `admin` / `cashier` accounts).
- **`FormMain`:** Displays the signed-in role and disables the **User Management** button when `CurrentRole != "Admin"`.
- **`FormCategoryManagement`, `FormCustomerManagement` & `FormUserManagement`:** Use `GetAuthenticatedClient()` to attach the Bearer Token to all CRUD/Search operations; disable the **Delete** button on `FormCategoryManagement` and `FormCustomerManagement` when `CurrentRole != "Admin"`. `FormUserManagement` supports creating, updating, locking, and deleting accounts (leave the Password field blank when editing to keep the current password).

## How to Run Backend API & WinForms Client Together

### Option 1: Using `dotnet` CLI (Windows PowerShell)
Open **Terminal 1** to run the Backend Web API (`https://localhost:7123`):
```powershell
dotnet run --project MiniSupermarket.API/MiniSupermarket.API.csproj --launch-profile https
```

Open **Terminal 2** to run the WinForms Client (`FormLogin`):
```powershell
dotnet run --project MiniSupermarket.WinForms/MiniSupermarket.WinForms.csproj
```

### Option 2: Using Visual Studio 2022
1. Open `Mini-SuperMarket-DoGiaBao.sln` in **Visual Studio 2022**.
2. If running local HTTPS for the first time, run `dotnet dev-certs https --trust` and select **Yes** to trust the development certificate.
3. Right-click the Solution in **Solution Explorer** -> **Configure Startup Projects...** -> select **Multiple startup projects**.
4. Set **Action = Start** for both `MiniSupermarket.API` and `MiniSupermarket.WinForms`, then press **F5**.
