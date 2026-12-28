# 🧾 Axon POS — Enterprise Point of Sale & Inventory System

An **Arabic RTL Windows Desktop Point of Sale (POS) & Inventory Management System** built with **.NET 9.0 WPF**, **Clean Architecture**, **MVVM**, and **Entity Framework Core 9.0**. Designed with a modern dark/light Material Design UI, Egyptian Pound (`ج.م`) currency support, thermal receipt printing, ZXing barcode generation, and automatic SQL Server-to-SQLite database failover.

![.NET 9](https://img.shields.io/badge/.NET-9.0%20WPF-512BD4?logo=dotnet)
![EF Core 9](https://img.shields.io/badge/EF%20Core-9.0.2-512BD4)
![Architecture](https://img.shields.io/badge/Architecture-Clean%20%2B%20MVVM-0A66C2)
![Database](https://img.shields.io/badge/DB-SQL%20Server%20%2F%20SQLite-CC2927)
![Tests](https://img.shields.io/badge/Tests-xUnit%20%2B%20Moq-2EA043)

---

## 📸 UI Showcase

<p align="center">
  <img src="Axon-UI/UX/titanium_pos_dashboard/screen.png" alt="Dashboard Overview" width="48%" />
  <img src="Axon-UI/UX/pos_terminal/screen.png" alt="POS Sales Terminal" width="48%" />
</p>
<p align="center">
  <img src="Axon-UI/UX/inventory_control/screen.png" alt="Inventory Control" width="48%" />
  <img src="Axon-UI/UX/reports_analytics/screen.png" alt="Reports & Analytics" width="48%" />
</p>

<details>
<summary>More Screens (Login & Product Management)</summary>
<p align="center">
  <img src="Axon-UI/UX/titanium_pos_login/screen.png" alt="Login Screen" width="48%" />
  <img src="Axon-UI/UX/product_management/screen.png" alt="Product Management" width="48%" />
</p>
</details>

---

## 🏛️ Architecture & Design Patterns

- **Clean Architecture (4-Layer Separation — `AxonPOS/Axon.slnx`)**:
  - **`Axon.Domain`**: Pure domain entities (`Product`, `Category`, `Sale`, `SaleLineItem`, `Invoice`, `Payment`, `Return`, `Expense`, `InventoryTransaction`, `StockMovement`, `User`, `Role`, `Permission`, `AuditLog`, etc.) and `BaseEntity` with zero external dependencies.
  - **`Axon.Application`**: Service interfaces (`IAuthenticationService`, `ISalesService`, `IInventoryService`, `IBarcodeService`, `IBackupService`, `IDatabaseConfigService`, `IPrintService`), generic `IRepository<T>`, DTOs, `AutoMapper`, and `FluentValidation`.
  - **`Axon.Infrastructure`**: `AxonDbContext` (EF Core 9), generic `Repository<T>`, SQL Server / SQLite migrations, BCrypt authentication, ZXing barcode generation, and database backup services.
  - **`Axon.UI`**: WPF Views & ViewModels (`net9.0-windows`), `ThemeService` (dark/light mode), `UserSessionService`, and `PrintService` (thermal/PDF visual printing).
  - **`Axon.Tests`**: `xUnit` + `Moq` unit test project (including `SalesServiceTests`).
- **MVVM Pattern**: Implemented using `CommunityToolkit.Mvvm` (`ObservableObject`, `[ObservableProperty]`, `[RelayCommand]`) and a shared `BaseViewModel`.
- **Generic Host & Dependency Injection**: Configured in `Axon.UI/App.xaml.cs` via `Host.CreateDefaultBuilder()` with Serilog file/console logging.
- **Dual-Engine Database Failover**: Connects to SQL Server (`.\SQLEXPRESS`, `AxonPOS`) by default and automatically falls back to local SQLite (`%APPDATA%\AxonPOS\AxonPOS.db`) or opens `DatabaseSetupWindow` if unavailable.

---

## 📂 Project Structure

```text
Axon_Poss/
├── README.md                          # Project documentation
├── ENTERPRISE_DOCUMENTATION.md        # Detailed schema & enterprise docs
├── تشغيل-البرنامج.bat                 # Windows quick-launch script
├── Axon-UI/                           # UI/UX design prototypes & screenshots
│   └── UX/                            # 25+ screens (code.html + screen.png) & DESIGN.md
└── AxonPOS/                           # Main .NET 9.0 Solution
    ├── Axon.slnx                      # Solution file
    ├── Axon.Domain/                   # Core Entities & BaseEntity
    │   ├── Common/                    # BaseEntity.cs
    │   └── Entities/                  # 18 domain entities (Product, Sale, InventoryTransaction, User, Role, etc.)
    ├── Axon.Application/              # Contracts, DTOs, Validation & Mapping
    │   ├── DTOs/Authentication/       # LoginDtos.cs
    │   └── Interfaces/                # IRepository<T> & 7 Service Interfaces
    ├── Axon.Infrastructure/           # Data Access & External Integrations
    │   ├── Data/                      # AxonDbContext.cs (with seeding) & Repository.cs
    │   ├── Migrations/                # EF Core Migrations
    │   └── Services/                  # Auth, Backup, Barcode, DatabaseConfig, Inventory, Sales, Print
    ├── Axon.UI/                       # WPF Presentation Layer (RTL Arabic)
    │   ├── App.xaml(.cs)              # DI Host, DB health check & startup routing
    │   ├── MainWindow.xaml(.cs)       # Navigation shell
    │   ├── Services/                  # PrintService, ThemeService, UserSessionService
    │   ├── ViewModels/                # BaseViewModel + 12 feature ViewModels
    │   ├── Views/                     # 16 XAML Views & Modal Windows
    │   └── Resources/                 # Locales & Styles (XAML ResourceDictionaries)
    └── Axon.Tests/                    # xUnit + Moq Unit Tests
```

---

## ✨ Core Features & Modules

- **🔐 Authentication & RBAC**: BCrypt password hashing, failed-attempt account lockout, and role-based startup routing (`Admin` → Dashboard, `Cashier` → POS Terminal).
- **🛒 POS Sales Terminal (`PosTerminalView`)**: Fast barcode/keyword product lookup, cart management, tax & discount calculation (`DiscountWindow`), checkout, and automatic stock deduction.
- **🖨️ Thermal Receipt & PDF Printing (`PrintService`)**: Direct WPF visual rendering to thermal printers or PDF.
- **📦 Inventory, Products & Barcodes**: Product/Category CRUD, `InventoryTransaction` & `StockMovement` audit trails, low-stock alerts, and `ZXing.Net` barcode generation/printing.
- **💰 Expenses, Profit/Loss & Reports**: Expense tracking (`AddExpenseWindow`), net P&L calculation, real-time dashboard KPIs, and UTF-8 CSV / PDF report exports.
- **🗄️ Database Setup & Backup**: Interactive `DatabaseSetupWindow` (`%APPDATA%\AxonPOS\dbconfig.json`) plus one-click database backup & restore.

---

## 🛠️ Tech Stack

| Layer | Technologies |
| :--- | :--- |
| **Framework & UI** | `.NET 9.0` (`net9.0-windows`), WPF, `MaterialDesignThemes` `5.3.2`, `CommunityToolkit.Mvvm` `8.4.2` |
| **Data & ORM** | Entity Framework Core `9.0.2` (SQL Server + SQLite), Repository Pattern |
| **Validation & Mapping** | `AutoMapper` `16.2.0`, `FluentValidation` `12.1.1` |
| **Security & Utilities** | `BCrypt.Net-Next` `4.2.0`, `ZXing.Net` `0.16.11`, `Serilog` (`9.0.0` / `6.1.1` / `7.0.0`) |
| **Testing** | `xUnit` `2.9.3`, `Moq` `4.20.72`, `coverlet.collector` |

---

## 🚀 Getting Started

### Prerequisites
- Windows 10/11 with **.NET 9.0 SDK**
- Optional: **SQL Server Express** (`.\SQLEXPRESS`) — if not present, the app automatically falls back to **SQLite**.

### Build, Test & Run
```powershell
# Restore & build the solution
dotnet restore AxonPOS/Axon.slnx
dotnet build AxonPOS/Axon.slnx

# Run unit tests
dotnet test AxonPOS/Axon.slnx

# Launch the WPF application
dotnet run --project AxonPOS/Axon.UI/Axon.UI.csproj
```

### Default Seeded Accounts
| Role | Username | Password |
| :--- | :--- | :--- |
| **Admin** | `admin` | `admin123` |
| **Cashier** | `cashier` | `cashier123` |
