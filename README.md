# Mini-SuperMarket-DoGiaBao

- **Mã định danh:** `DoGiaBao_2124110330_CCQ2411E`
- **Sinh viên thực hiện:** Đỗ Gia Bảo
- **MSSV:** `2124110330`
- **Lớp:** `CCQ2411E`

Hệ thống **Quản lý Siêu thị Mini** gồm Backend RESTful Web API (`MiniSupermarket.API`) và ứng dụng Desktop Client (`MiniSupermarket.WinForms`) được xây dựng trên **.NET 8.0**.

## Cấu trúc Solution

```text
Mini-SuperMarket-DoGiaBao/
├── Mini-SuperMarket-DoGiaBao.sln
├── .gitignore
├── README.md
├── MiniSupermarket.API/
│   ├── Controllers/
│   │   ├── CategoriesController.cs
│   │   └── CustomersController.cs
│   ├── Models/
│   │   ├── Category.cs
│   │   └── Customer.cs
│   ├── Properties/
│   │   └── launchSettings.json
│   └── Program.cs
└── MiniSupermarket.WinForms/
    ├── FormMain.cs / FormMain.Designer.cs
    ├── FormCategoryManagement.cs / FormCategoryManagement.Designer.cs
    ├── FormCustomerManagement.cs / FormCustomerManagement.Designer.cs
    └── Program.cs
```

## Danh sách API Endpoints

Base URL (HTTPS Development): `https://localhost:7123` (Swagger UI: `https://localhost:7123/swagger`)

### 1. Phân hệ Nhóm hàng (`Categories`)
| Phương thức | Endpoint | Mô tả |
|---|---|---|
| `GET` | `/api/categories` | Lấy toàn bộ danh sách nhóm hàng (5 bản ghi mẫu In-Memory) |
| `GET` | `/api/categories/{id}` | Lấy chi tiết nhóm hàng theo ID (`404` nếu không tồn tại) |
| `GET` | `/api/categories/search?keyword=...` | Tìm kiếm nhóm hàng theo tên (`400` nếu từ khóa rỗng) |
| `POST` | `/api/categories` | Thêm mới nhóm hàng (`400` nếu tên rỗng, trả `201 Created`) |
| `PUT` | `/api/categories/{id}` | Cập nhật nhóm hàng theo ID (`204 NoContent` / `404 NotFound`) |
| `DELETE` | `/api/categories/{id}` | Xóa nhóm hàng theo ID (`204 NoContent` / `404 NotFound`) |

### 2. Phân hệ Khách hàng (`Customers`)
| Phương thức | Endpoint | Mô tả |
|---|---|---|
| `GET` | `/api/customers` | Lấy toàn bộ danh sách khách hàng (5 bản ghi mẫu In-Memory) |
| `GET` | `/api/customers/{id}` | Lấy chi tiết khách hàng theo ID (`404` nếu không tồn tại) |
| `GET` | `/api/customers/search?keyword=...` | Tìm kiếm theo tên hoặc số điện thoại (`400` nếu từ khóa rỗng) |
| `POST` | `/api/customers` | Thêm khách hàng mới (`400` nếu thiếu tên/SĐT, `409 Conflict` nếu trùng SĐT, trả `201 Created`) |
| `PUT` | `/api/customers/{id}` | Cập nhật 5 trường thông tin khách hàng (`204 NoContent` / `404 NotFound`) |
| `DELETE` | `/api/customers/{id}` | Xóa khách hàng theo ID (`204 NoContent` / `404 NotFound`) |

## Hướng dẫn chạy song song Backend API & WinForms Client

### Cách 1: Dùng `dotnet` CLI (Windows PowerShell)
Mở **Terminal 1** để chạy Backend Web API (`https://localhost:7123`):
```powershell
dotnet run --project MiniSupermarket.API/MiniSupermarket.API.csproj --launch-profile https
```

Mở **Terminal 2** để chạy ứng dụng WinForms Client:
```powershell
dotnet run --project MiniSupermarket.WinForms/MiniSupermarket.WinForms.csproj
```

### Cách 2: Dùng Visual Studio 2022
1. Mở file `Mini-SuperMarket-DoGiaBao.sln` bằng **Visual Studio 2022**.
2. Nếu là lần đầu chạy HTTPS cục bộ, chạy lệnh `dotnet dev-certs https --trust` và chọn **Yes** để tin cậy chứng chỉ phát triển.
3. Chuột phải vào Solution trong **Solution Explorer** -> **Configure Startup Projects...** -> chọn **Multiple startup projects**.
4. Đặt **Action = Start** cho cả `MiniSupermarket.API` và `MiniSupermarket.WinForms`, sau đó nhấn **F5**.
