# Mini-SuperMarket-DoGiaBao

- **Mã định danh:** `DoGiaBao_2124110330_CCQ2411E`
- **Sinh viên thực hiện:** Đỗ Gia Bảo
- **MSSV:** `2124110330`
- **Lớp:** `CCQ2411E`

Hệ thống **Quản lý Siêu thị Mini** gồm Backend RESTful Web API (`MiniSupermarket.API`) và ứng dụng Desktop Client (`MiniSupermarket.WinForms`) được xây dựng trên **.NET 8.0**, tích hợp **SQL Server & Entity Framework Core 8 Code-First (`SupermarketDbContext`), bảo mật JWT (Stateless Authentication), phân quyền theo Role (`Admin` / `Cashier`), Data Annotations Validation và phân hệ Quản lý Người dùng (`Users`) đồng bộ với `AuthController`**.

## Cấu trúc Nhánh (Branch Structure)

| Nhánh | Nội dung chính |
|---|---|
| `buoi-1` | API CRUD cơ bản (In-Memory) cho `Categories` & `Customers` + WinForms Client |
| `buoi-2` | Bảo mật JWT (`AuthController`), phân quyền Role (`Admin`/`Cashier`), Data Annotations & `Users` |
| `buoi-3` | Tích hợp **SQL Server** & **EF Core 8 Code-First** (`SupermarketDbContext`, Migrations, `async/await`) |
| `main` | Nhánh chính đồng bộ phiên bản hoàn chỉnh mới nhất |

## Cấu trúc Solution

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

## Cấu hình SQL Server & EF Core Migrations

- **Database:** `DoGiaBaoMiniSupermarketDb` (tạo tự động qua EF Core Code-First với đủ **6 bảng cốt lõi**: `Users`, `Categories`, `Products`, `Customers`, `Orders`, `OrderDetails` cùng dữ liệu mồi **15 nhóm hàng**, `5` sản phẩm, `3` khách hàng, `3` tài khoản, `2` hóa đơn, `3` chi tiết hóa đơn).
- **Mẫu Connection String trong `MiniSupermarket.API/appsettings.json`:**
  - **Máy cá nhân (Windows Authentication / LocalDB):**
    ```json
    "ConnectionStrings": {
      "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=DoGiaBaoMiniSupermarketDb;Trusted_Connection=True;TrustServerCertificate=True;"
    }
    ```
  - **Máy phòng thực hành (SQL Server Authentication `sa`):**
    ```json
    "ConnectionStrings": {
      "DefaultConnection": "Server=.;Database=DoGiaBaoMiniSupermarketDb;User Id=sa;Password=123456;MultipleActiveResultSets=true;TrustServerCertificate=True"
    }
    ```
- **Khởi tạo / Cập nhật Database:**
  - Package Manager Console (Visual Studio): `Update-Database`
  - .NET CLI: `dotnet ef database update --project MiniSupermarket.API`

## Bảo mật JWT & Tài khoản Kiểm thử (Seeded `Users`)

- **Xác thực JWT Bearer:** Tất cả endpoint nghiệp vụ (`Categories`, `Customers`, `Users`) yêu cầu header `Authorization: Bearer <token>` (ký `HS256`, thời hạn 2 giờ). Swagger UI (`https://localhost:7123/swagger`) có sẵn nút **Authorize** để dán `Bearer <token>` kiểm thử trực tiếp.
- **Tài khoản mẫu được Seed trong SQL Server (`POST /api/auth/login`):**

| ID | Tài khoản | Mật khẩu | Họ và tên | Vai trò (`Role`) | Trạng thái | Quyền hạn |
|---|---|---|---|---|---|---|
| `1` | `admin` | `123456` | Quản trị viên hệ thống | `Admin` | Hoạt động | Toàn quyền: Nhóm hàng, Dashboard Admin, POS, Khách hàng, **Quản lý Người dùng** |
| `2` | `cashier` | `123456` | Nhân viên Thu ngân 1 | `Cashier` | Hoạt động | Xem/Tìm/Thêm/Sửa Nhóm hàng & Khách hàng, POS Thu ngân (khóa Xóa Nhóm hàng/Khách hàng & Quản lý Người dùng) |
| `3` | `cashier2` | `123456` | Nhân viên Thu ngân 2 | `Cashier` | Hoạt động | Tương tự `cashier` |

## Danh sách API Endpoints

Base URL (HTTPS Development): `https://localhost:7123` (Swagger UI: `https://localhost:7123/swagger`)

### 1. Xác thực (`AuthController`)
| Phương thức | Endpoint | Quyền | Mô tả |
|---|---|---|---|
| `POST` | `/api/auth/login` | Public | Tra cứu từ bảng `Users` trong SQL Server, trả `200 OK` `{ success, token, role }`, `401` nếu sai tài khoản/mật khẩu, `403` nếu `IsActive == false` |

### 2. Phân hệ Nhóm hàng (`CategoriesController` — `[Authorize]`)
| Phương thức | Endpoint | Quyền | Mô tả |
|---|---|---|---|
| `GET` | `/api/categories` | `Admin`, `Cashier` | Lấy toàn bộ danh sách nhóm hàng từ SQL Server (`15` bản ghi mẫu Seeded) |
| `GET` | `/api/categories/{id}` | `Admin`, `Cashier` | Lấy chi tiết nhóm hàng theo ID (`404` nếu không tồn tại) |
| `GET` | `/api/categories/search?keyword=...` | `Admin`, `Cashier` | Tìm kiếm nhóm hàng theo tên (`400` nếu từ khóa rỗng) |
| `POST` | `/api/categories` | `Admin`, `Cashier` | Thêm mới nhóm hàng (`400` nếu tên rỗng, trả `201 Created`) |
| `PUT` | `/api/categories/{id}` | `Admin`, `Cashier` | Cập nhật nhóm hàng theo ID (`204 NoContent` / `404 NotFound`) |
| `DELETE` | `/api/categories/{id}` | **`Admin`** | Xóa nhóm hàng theo ID (`403 Forbidden` nếu là `Cashier`, `204 NoContent` nếu là `Admin`) |
| `GET` | `/api/categories/admin-dashboard` | `Admin` | Kiểm tra quyền quản trị (`403 Forbidden` nếu là `Cashier`) |
| `GET` | `/api/categories/staff-pos` | `Admin`, `Cashier` | Kiểm tra màn hình POS Thu ngân |

### 3. Phân hệ Khách hàng (`CustomersController` — `[Authorize(Roles = "Admin,Cashier")]`)
| Phương thức | Endpoint | Quyền | Mô tả |
|---|---|---|---|
| `GET` | `/api/customers` | `Admin`, `Cashier` | Lấy toàn bộ danh sách khách hàng từ SQL Server (`3` bản ghi mẫu Seeded) |
| `GET` | `/api/customers/{id}` | `Admin`, `Cashier` | Lấy chi tiết khách hàng theo ID (`404` nếu không tồn tại) |
| `GET` | `/api/customers/search?keyword=...` | `Admin`, `Cashier` | Tìm kiếm theo tên hoặc số điện thoại (`400` nếu từ khóa rỗng) |
| `POST` | `/api/customers` | `Admin`, `Cashier` | Thêm khách hàng mới (`400` nếu vi phạm Data Annotations, `409 Conflict` nếu trùng SĐT, `201 Created`) |
| `PUT` | `/api/customers/{id}` | `Admin`, `Cashier` | Cập nhật 5 trường thông tin khách hàng (`204 NoContent` / `404 NotFound`) |
| `DELETE` | `/api/customers/{id}` | **`Admin`** | Xóa khách hàng theo ID (`403 Forbidden` nếu là `Cashier`, `204 NoContent` nếu là `Admin`) |

### 4. Phân hệ Quản lý Người dùng (`UsersController` — `[Authorize(Roles = "Admin")]`)
| Phương thức | Endpoint | Quyền | Mô tả |
|---|---|---|---|
| `GET` | `/api/users` | **`Admin`** | Lấy danh sách người dùng (`UserResponseDto`, ẩn `Password`) |
| `GET` | `/api/users/{id}` | **`Admin`** | Lấy chi tiết người dùng theo ID (`404` nếu không tồn tại) |
| `GET` | `/api/users/search?keyword=...` | **`Admin`** | Tìm kiếm theo `Username` hoặc `FullName` (`400` nếu từ khóa rỗng) |
| `POST` | `/api/users` | **`Admin`** | Tạo người dùng mới (`400` nếu sai Validation/Role, `409 Conflict` nếu trùng `Username`, `201 Created`) |
| `PUT` | `/api/users/{id}` | **`Admin`** | Cập nhật `FullName`, `Role`, `IsActive` (chỉ đổi `Password` khi nhập mật khẩu >= 6 ký tự) |
| `DELETE` | `/api/users/{id}` | **`Admin`** | Xóa người dùng (`400 BadRequest` nếu xóa `admin` mặc định hoặc tài khoản đang đăng nhập) |

## WinForms Client (`SessionManager`, `FormLogin` & Phân quyền Giao diện)

- **`SessionManager` & `ApiClientService`:** Lưu trữ `JwtToken` và `CurrentRole` dùng chung giữa các Form, tự động gắn header `Authorization: Bearer <token>` cho mọi yêu cầu HTTP.
- **`FormLogin`:** Màn hình khởi chạy mặc định (`Program.cs`), xác thực qua `POST /api/auth/login` trước khi mở `FormMain` (hỗ trợ nút **Đăng xuất** để chuyển đổi tài khoản `admin` / `cashier`).
- **`FormMain`:** Hiển thị vai trò đang đăng nhập và khóa nút **Quản lý Người dùng** (`"Quản lý Người dùng (Chỉ Admin)"`) nếu `CurrentRole != "Admin"`.
- **`FormCategoryManagement`, `FormCustomerManagement` & `FormUserManagement`:** Dùng `GetAuthenticatedClient()` gắn Bearer Token cho toàn bộ thao tác CRUD/Tìm kiếm; khóa nút **Xóa** (`"Xóa (Chỉ Admin)"`) trên `FormCategoryManagement` và `FormCustomerManagement` nếu `CurrentRole != "Admin"`. `FormUserManagement` hỗ trợ tạo/cập nhật/khóa/xóa tài khoản (để trống ô Mật khẩu khi Sửa nếu không muốn đổi mật khẩu).

## Hướng dẫn chạy song song Backend API & WinForms Client

### Cách 1: Dùng `dotnet` CLI (Windows PowerShell)
Mở **Terminal 1** để chạy Backend Web API (`https://localhost:7123`):
```powershell
dotnet run --project MiniSupermarket.API/MiniSupermarket.API.csproj --launch-profile https
```

Mở **Terminal 2** để chạy ứng dụng WinForms Client (`FormLogin`):
```powershell
dotnet run --project MiniSupermarket.WinForms/MiniSupermarket.WinForms.csproj
```

### Cách 2: Dùng Visual Studio 2022
1. Mở file `Mini-SuperMarket-DoGiaBao.sln` bằng **Visual Studio 2022**.
2. Nếu là lần đầu chạy HTTPS cục bộ, chạy lệnh `dotnet dev-certs https --trust` và chọn **Yes** để tin cậy chứng chỉ phát triển.
3. Chuột phải vào Solution trong **Solution Explorer** -> **Configure Startup Projects...** -> chọn **Multiple startup projects**.
4. Đặt **Action = Start** cho cả `MiniSupermarket.API` và `MiniSupermarket.WinForms`, sau đó nhấn **F5**.
