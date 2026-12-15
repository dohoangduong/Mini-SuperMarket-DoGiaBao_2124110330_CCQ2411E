# Mini-SuperMarket-DoGiaBao

- **Identifier:** `DoGiaBao_2124110330_CCQ2411E`
- **Student Name:** Do Gia Bao
- **Student ID:** `2124110330`
- **Class:** `CCQ2411E`

The **Mini Supermarket Management** system consists of a Backend RESTful Web API (`MiniSupermarket.API`) and a Desktop Client (`MiniSupermarket.WinForms`) built on **.NET 8.0**.

## Solution Structure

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

## API Endpoints

Base URL (HTTPS Development): `https://localhost:7123` (Swagger UI: `https://localhost:7123/swagger`)

### 1. Categories Module (`Categories`)
| Method | Endpoint | Description |
|---|---|---|
| `GET` | `/api/categories` | Retrieve all categories (`5` In-Memory sample records) |
| `GET` | `/api/categories/{id}` | Retrieve category details by ID (`404` if not found) |
| `GET` | `/api/categories/search?keyword=...` | Search categories by name (`400` if keyword is empty) |
| `POST` | `/api/categories` | Create a new category (`400` if name is empty, returns `201 Created`) |
| `PUT` | `/api/categories/{id}` | Update a category by ID (`204 NoContent` / `404 NotFound`) |
| `DELETE` | `/api/categories/{id}` | Delete a category by ID (`204 NoContent` / `404 NotFound`) |

### 2. Customers Module (`Customers`)
| Method | Endpoint | Description |
|---|---|---|
| `GET` | `/api/customers` | Retrieve all customers (`5` In-Memory sample records) |
| `GET` | `/api/customers/{id}` | Retrieve customer details by ID (`404` if not found) |
| `GET` | `/api/customers/search?keyword=...` | Search by name or phone number (`400` if keyword is empty) |
| `POST` | `/api/customers` | Create a new customer (`400` if name/phone is missing, `409 Conflict` on duplicate phone number, returns `201 Created`) |
| `PUT` | `/api/customers/{id}` | Update all 5 customer fields (`204 NoContent` / `404 NotFound`) |
| `DELETE` | `/api/customers/{id}` | Delete a customer by ID (`204 NoContent` / `404 NotFound`) |

## How to Run Backend API & WinForms Client Together

### Option 1: Using `dotnet` CLI (Windows PowerShell)
Open **Terminal 1** to run the Backend Web API (`https://localhost:7123`):
```powershell
dotnet run --project MiniSupermarket.API/MiniSupermarket.API.csproj --launch-profile https
```

Open **Terminal 2** to run the WinForms Client:
```powershell
dotnet run --project MiniSupermarket.WinForms/MiniSupermarket.WinForms.csproj
```

### Option 2: Using Visual Studio 2022
1. Open `Mini-SuperMarket-DoGiaBao.sln` in **Visual Studio 2022**.
2. If running local HTTPS for the first time, run `dotnet dev-certs https --trust` and select **Yes** to trust the development certificate.
3. Right-click the Solution in **Solution Explorer** -> **Configure Startup Projects...** -> select **Multiple startup projects**.
4. Set **Action = Start** for both `MiniSupermarket.API` and `MiniSupermarket.WinForms`, then press **F5**.
