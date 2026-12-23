<div align="center">

# 🏢 RentBox — Commercial Mall Management Platform

### *A Full-Stack Multi-Tier .NET Web System for Dynamic Mall Configuration, Interactive 2D Floor Maps, Store Leasing, Tenant Complaints & Real-Time SVG Analytics*

[![C# / .NET](https://img.shields.io/badge/C%23-.NET-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![Blazor](https://img.shields.io/badge/Frontend-Blazor-512BD4?style=for-the-badge&logo=blazor&logoColor=white)](https://dotnet.microsoft.com/apps/aspnet/web-apps/blazor)
[![ASP.NET Core API](https://img.shields.io/badge/Backend-ASP.NET_Core_Web_API-0078D4?style=for-the-badge&logo=dotnet&logoColor=white)](https://learn.microsoft.com/aspnet/core/web-api/)
[![SQL Server LocalDB](https://img.shields.io/badge/Database-SQL_Server_LocalDB-CC2927?style=for-the-badge&logo=microsoftsqlserver&logoColor=white)](https://learn.microsoft.com/sql/)
[![Dapper](https://img.shields.io/badge/ORM-Dapper-00B4D8?style=for-the-badge&logo=nuget&logoColor=white)](https://github.com/DapperLib/Dapper)
[![SVG Charts](https://img.shields.io/badge/Data_Viz-Custom_SVG_Charts-FF6B6B?style=for-the-badge&logo=svg&logoColor=white)](#4--analytics--printable-reports)
[![Architecture](https://img.shields.io/badge/Architecture-4--Tier_(55_Files)-2ECC71?style=for-the-badge)](#%EF%B8%8F-system-architecture)

<p align="center">
  <a href="#-about-the-project">About</a> •
  <a href="#-key-features">Features</a> •
  <a href="#-mall-plans--floor-blueprints">Mall Plans</a> •
  <a href="#%EF%B8%8F-system-architecture">Architecture</a> •
  <a href="#-database-schema">Database</a> •
  <a href="#-routes--api-reference">Routes & API</a> •
  <a href="#-getting-started">Getting Started</a> •
  <a href="#-screenshots">Screenshots</a>
</p>

</div>

---

## 📖 About The Project

**RentBox** is an end-to-end commercial mall management and storefront leasing platform built with **C#**, **Blazor**, **ASP.NET Core Web API**, **Dapper**, and **SQL Server LocalDB**.

Instead of modeling a basic single-store inventory system, RentBox tackles the real-world operational workflow of a multi-level commercial mall — from **constructing a customizable building layout** (underground parking levels, commercial floors, optional rooftop gym, and auto-seeded retail units) to **matching commercial tenants by business category**, **preventing overlapping leases with atomic approval logic**, **resolving photo-backed tenant complaints**, and **generating custom SVG analytics and print-ready executive reports**.

### 💡 Why RentBox? (Manual Chaos vs. Digital Control)

| Pain Point in Manual Mall Management | RentBox Solution |
| :--- | :--- |
| 📝 **Spreadsheet & paper lease requests** cause delays and human error | Centralized digital lease queue with instant status tracking (`Waiting`, `Confirmed`, `Rejected`, `Active`, `Future`, `Past`, `Overdue`) |
| ⚠️ **Double-booking / overlapping rentals** on popular units | Atomic manager approval: confirming one request automatically rejects competing pending requests for the same store |
| 🔍 **Lack of real-time storefront visibility** for prospective tenants | Interactive 2D floor-by-floor mall map with color-coded availability, active tenant badges, and multi-criteria filtering |
| 🏷️ **Unmatched store categories** (e.g., wrong business type per unit) | Strict category-matching engine pairing client business profiles with 1–3 allowed categories per store |
| 🛠️ **Disorganized maintenance & security complaints** | Structured ticket system with category, priority (`Low` → `Emergency`), photo evidence uploads, status workflow & manager replies |
| 📊 **No instant financial or occupancy insights** | Built-in **custom SVG bar & pie charts** plus **5 filterable, sortable, print-ready reports** |

---

## ✨ Key Features

### 1. 🧑‍💼 Manager Portal
- **One-Time Mall Builder Wizard (`/createmall`)**: Choose from **Regular**, **Custom**, or **Full** configurations across **23 Israeli cities**, preview every floor (parking, retail, and rooftop) live, toggle a rooftop gym, see real-time pricing, and automatically seed every store unit in SQL Server.
- **Executive Dashboard (`/managerHome`)**: Central hub with mall overview, quick navigation sidebar (`ManagerLayout`), year selector for annual earnings charts, and direct links to all 8 analytics/reporting pages.
- **Visual Store & Category Editor (`/updateStores`)**:
  - Browse the 2D interactive mall map with live multi-filter highlighting (price range, up to 3 categories, floor area `m²`, status).
  - Inspect store details, current/future leases, and inline pending requests directly beside the map.
  - Update daily rental price *(applies only to new orders — historical leases stay locked)*, swap store images, and assign **1–3 categories**.
  - Full **Category CRUD**: add new categories, rename existing ones, or safely delete unassigned categories.
- **Lease Request & Order Management (`/rents`)**:
  - Filter across client, store, date range, and 7 lifecycle states.
  - Automatic **overdue pending-request alert banner** (`showOverdueAlert`) on page load.
  - View tenant complaint history and store complaint count right inside the decision flow before approving or rejecting.
  - One-click **atomic confirmation** that auto-rejects competing requests for the same store.
- **Complaint Resolution Center (`/reports`)**:
  - Filter tickets by store, client, priority, and status *(defaults to unfinished statuses with smart fallback to all if none match)*.
  - Transition complaint status (`Pending` → `InProgress` → `Escalated` → `Resolved`) and attach a written resolution note (up to 1,000 chars).
  - Delete closed/resolved complaints after a tenant's lease ends *(automatically cleans up attached image files from disk)*.

### 2. 🛍️ Tenant / Client Portal (`/order`)
- **Real Company Onboarding**: Sign-up pulls live corporate names and websites from the public `mvila/big-companies` JSON dataset via `ClientService`, pairing each tenant with their business category.
- **Interactive 2D Mall Explorer**: Navigate between floors (`-Parking` → `Ground` → `Upper Floors` → `Rooftop`), inspect neighboring tenants *(e.g., strategically leasing next to a major anchor brand)*, and filter units by price, category, size (`10 / 50 / 200 / 300 m²`), and status.
- **Smart Lease Request Flow**:
  - Only eligible storefronts matching the tenant's business category can be requested.
  - Automatically defaults to a **6-month lease starting next month** (minimum 1 month, max 5 years) with live cost calculation and an optional pitch note to the manager.
  - Visual **hourglass state** marks units awaiting manager approval.
- **My Leases & Requests Cart**: Track pending, confirmed, active, rejected, and past leases; modify end dates or withdraw requests within the **15-day unconfirmed edit window** (with conflict checking against subsequent orders).
- **Photo-Backed Complaint Submission**: File maintenance, security, cleaning, billing, noise, safety, or other reports against active leases — complete with priority level, description validation, and image evidence upload (`image/*`, up to **10 MB**), plus live visibility into manager responses.

### 3. 🗺️ Interactive 2D Mall Map Engine
- Renders every level programmatically inside Razor views:
  - **Underground Parking (`-1` to `-5`)**: Multi-zone parking bays & internal roadway graphics.
  - **Ground Floor (`0`)**: Entrances **`E1`–`E4`**, 41 regular stores, 2 large anchor units, 18 central kiosks, escalators, elevators, restrooms & staircases.
  - **Upper Commercial Floors (`1`–`3`)**: 45 regular stores, 3 large anchor units, 23 kiosks, vertical transit cores & restrooms.
  - **Rooftop (`N`)**: Optional **Gym** facility, rooftop & accessible parking bays, HVAC units, solar panels, satellite dish & electrical distribution board.
- Dynamic visual states distinguish selected units, eligible units, filtered matches, tenant-owned past/present/future leases, pending requests, and occupied/vacant spaces.

### 4. 📊 Analytics & Printable Reports

Built **without heavy third-party charting libraries** — every graph is rendered dynamically using parameterized **inline SVG math** in Blazor!

| Type | Page / File | Route | Highlights |
| :---: | :--- | :--- | :--- |
| 📈 Bar Chart | `W_Column_MounthlyEarn.razor` | `/report/Column/{Year}` | Monthly mall earnings bar chart for a selected year with dynamic scaling |
| 🥧📊 5-Chart Suite | `W_Rent_Available_C_P.razor` | `/report/AllCharts` | 2 pie charts (available & rented per floor), 2 bar charts (available & rented per floor) + 1 overall occupancy pie chart |
| 📊 Dual Bar Chart | `W_ReportCatStat.razor` | `/report/ReportCatStat` | Complaint counts grouped by `ReportCategory` and by `ReportStatus` |
| 🖨️ List Report | `Z_List_Stores.razor` | `/report/stores` | Filter by status, floor, `m²`, price & *becoming-available* timeframe; toggle rental details; sort; print |
| 🖨️ List Report | `Z_List_Clients.razor` | `/report/clients` | Filter by category & **Top 10 / 15 / 20 Clients by Reports**; optional report count column; sort; print |
| 🖨️ List Report | `Z_List_Detailed.razor` | `/report/detailed` | Full rental breakdown joined with every associated complaint per order; sort; print |
| 🖨️ List Report | `Z_List_O_PerMonth.razor` | `/report/o_per_m` | Monthly order volume for a chosen year; sortable by month or count; print |
| 🖨️ List Report | `Z_List_Reports.razor` | `/report/reports` | Filter complaints by category, status & priority; sort; print |

> Every `Z_List_*` report hides its filter controls cleanly when printing (`Print Report`) so managers get crisp, paper-ready summaries.

---

## 🏗️ Mall Plans & Floor Blueprints

Managers configure the physical mall once during onboarding (`/createmall`). Pricing is computed automatically via `Mall.CalculateMallPrice()`:

$$\text{MallPrice} = (\text{Floors} \times 1{,}000{,}000) + (\text{ParkingFloors} \times 500{,}000) + (\text{HasGym} \ ? \ 2{,}000{,}000 : 0)$$

| Plan | Commercial Floors | Parking Floors | Rooftop Gym | Total Rentable Units | Calculated Price* |
| :--- | :---: | :---: | :---: | :---: | :---: |
| 🟢 **Regular Mall** | `1` (Ground) | `1` | Optional | `61` *(or `62` w/ gym)* | `1,500,000` *(or `3,500,000` w/ gym)* |
| 🟡 **Custom Mall** | `1 – 4` | `1 – 5` | Optional | `61 – 275` | `1,500,000 – 8,500,000` |
| 🟣 **Full Mall** | `4` (Floors `0–3`) | `5` (`-1` to `-5`) | Included ✅ | `275` | `8,500,000` |

*\*Displayed via `.ToString("C0")` in the UI using the server's active culture currency symbol.*

### Auto-Seeded Unit Tiers (`_Store_Dal.InsertStores`)

| Floor / Unit Type | Regular (`50 m²`) | Large (`200 m²`) | Kiosk (`10 m²`) | Gym (`300 m²`) | Floor Total |
| :--- | :---: | :---: | :---: | :---: | :---: |
| **Ground Floor (`0`)** | 41 × `100/day` | 2 × `200/day` | 18 × `50/day` | — | **61 units** |
| **Upper Floors (`1` to `N-1`)** | 45 × `100/day` | 3 × `200/day` | 23 × `50/day` | — | **71 units / floor** |
| **Rooftop (`N`, optional)** | — | — | — | 1 × `10,000/day` | **1 unit** *(dedicated `Gym` category)* |

> **23 Supported Israeli Cities**: Tel Aviv, Jerusalem, Haifa, Rishon LeZion, Petah Tikva, Ashdod, Netanya, Beersheba, Holon, Bnei Brak, Ramat Gan, Ashkelon, Rehovot, Bat Yam, Herzliya, Modi'in, Kfar Saba, Hadera, Ra'anana, Eilat, Acre, Nahariya, and Karmiel.

---

## ⚙️ System Architecture

RentBox follows a clean **4-project N-Tier architecture** (**55 source files** total), strictly separating shared domain models, SQL data access, REST endpoints, and the Blazor UI.

```mermaid
flowchart LR
    subgraph UI["🎨 Clients.Blazor (UI & Services)"]
        Pages["16 Razor Pages\n+ 2 Layout Components"]
        Svcs["10 Typed Services\n(HTTP, File, Session, State)"]
        Files[("wwwroot/Pictures/\nStores & Reports (≤10MB)")]
    end

    subgraph API["🔌 Clients.API (REST Layer)"]
        Ctrl["7 API Controllers\nhttps://localhost:7160/api/*"]
    end

    subgraph DAL["🗄️ Clients.Data (Data Access)"]
        Repo["7 Table DAL Classes\n+ _Dal.cs (Dapper)"]
    end

    subgraph Shared["📦 Clients.Model (Shared)"]
        Models["9 Domain Models\n+ 3 Validation Attributes\n+ 4 Enums"]
    end

    DB[("💾 SQL Server LocalDB\nDb_Clients.mdf (7 Tables)")]
    Ext["🌐 GitHub JSON Feed\nmvila/big-companies"]

    Pages --> Svcs
    Svcs -->|"REST / JSON"| Ctrl
    Svcs -->|"Read / Write Images"| Files
    Svcs -.->|"Company Directory"| Ext
    Ctrl --> Repo
    Repo -->|"Parameterized SQL\n& Multi-Mapping JOINs"| DB
    UI -.-> Shared
    API -.-> Shared
    DAL -.-> Shared
```

### 📂 Solution Structure (55 Files)

```text
RentBox/
├── 📦 Clients.Model/                        # Shared domain entities, enums & validators (12 files)
│   ├── Model/
│   │   ├── Category.cs                      # Store & client business category
│   │   ├── Client.cs                        # Commercial tenant account & company metadata
│   │   ├── Company.cs                       # External company record (Name + URL)
│   │   ├── Login.cs                         # Login form binding model
│   │   ├── Mall.cs                          # Mall configuration & CalculateMallPrice()
│   │   ├── Manager.cs                       # Mall manager account with regex validation
│   │   ├── Order.cs                         # Store lease agreement & approval flag
│   │   ├── Report.cs                        # Complaint model + Category/Status/Priority enums
│   │   └── Store.cs                         # Physical unit + Store.Status enum
│   └── Validation/
│       ├── DateAfterAttribute.cs            # Reflection-based strict date ordering
│       ├── DateNotInPastAttribute.cs        # Rejects past start dates on new orders
│       └── DateWithinYearsAttribute.cs      # Enforces max 5-year lease window
│
├── 🗄️ Clients.Data/                         # Dapper + SQL Server LocalDB DAL (8 files)
│   ├── _Dal.cs                              # Connection string, QuerySql (incl. multi-map) & ExecuteSql
│   ├── _Order_Dal.cs                        # 6-table JOIN hydration for orders
│   ├── _Store_Dal.cs                        # Store CRUD + InsertStores() mall generator
│   ├── Category_Dal.cs
│   ├── Client_Dal.cs
│   ├── Mall_Dal.cs
│   ├── Manager_Dal.cs
│   └── Report_Dal.cs                        # 7-table JOIN hydration for complaints
│
├── 🔌 Clients.API/                          # ASP.NET Core Web API Controllers (7 files)
│   └── Controllers/
│       ├── CategoryController.cs            # /api/Category
│       ├── ClientsController.cs             # /api/Clients
│       ├── MallController.cs                # /api/Mall
│       ├── ManagerController.cs             # /api/Manager
│       ├── OrderController.cs               # /api/Order
│       ├── ReportController.cs              # /api/Report
│       └── StoreController.cs               # /api/Store
│
└── 🎨 Clients.Blazor/                       # Blazor Frontend, Services & SVG Charts (28 files)
    ├── Services/
    │   ├── CategoryService.cs               # Typed HttpClient wrapper
    │   ├── ClientService.cs                 # HttpClient + external big-companies feed
    │   ├── FileService.cs                   # wwwroot/Pictures upload, dedup & deletion (≤10 MB)
    │   ├── MallService.cs
    │   ├── ManagerService.cs
    │   ├── OrderService.cs                  # API wrapper + monthly filtering/grouping helpers
    │   ├── ReportService.cs
    │   ├── SessionStorageService.cs         # JS interop browser session persistence
    │   ├── StoreService.cs
    │   └── UserStateService.cs              # Active user email & UserRole state
    ├── Layout/
    │   ├── InteractiveButton.razor
    │   └── ManagerLayout.razor              # Manager sidebar & navigation shell
    └── Pages/
        ├── Home.razor                       # /
        ├── Login.razor                      # /login
        ├── CreateMall.razor                 # /createmall
        ├── ManagerHome.razor                # /managerHome
        ├── ManagerRents.razor               # /rents
        ├── ManagerReports.razor             # /reports
        ├── ManagerUpdate.razor              # /updateStores
        ├── ClientAll.razor                  # /order
        ├── W_Column_MounthlyEarn.razor      # /report/Column/{Year}
        ├── W_Rent_Available_C_P.razor       # /report/AllCharts
        ├── W_ReportCatStat.razor            # /report/ReportCatStat
        ├── Z_List_Clients.razor             # /report/clients
        ├── Z_List_Detailed.razor            # /report/detailed
        ├── Z_List_O_PerMonth.razor          # /report/o_per_m
        ├── Z_List_Reports.razor             # /report/reports
        └── Z_List_Stores.razor              # /report/stores
```

---

## 🗄️ Database Schema

The application connects to **SQL Server LocalDB** (`(LocalDB)\MSSQLLocalDB`) via `Db_Clients.mdf` inside `Clients.Data`. Complex relational graphs are hydrated cleanly in **Dapper** using multi-mapping (`splitOn: "Id"`).

```mermaid
erDiagram
    Table_Manager ||--o| Table_Mall : "manages"
    Table_Category ||--o{ Table_Client : "classifies"
    Table_Category ||--o{ Table_Store : "Category1 (req)"
    Table_Category |o--o{ Table_Store : "Category2 (opt)"
    Table_Category |o--o{ Table_Store : "Category3 (opt)"
    Table_Client ||--o{ Table_Order : "submits"
    Table_Store ||--o{ Table_Order : "leased_in"
    Table_Order ||--o{ Table_Report : "receives"

    Table_Manager {
        int Id PK
        string Name
        string Email
        string Password
    }
    Table_Mall {
        int Id PK
        int NumberOfFloors
        int NumberOfParkingFloors
        string MallName
        bool HasGym
        string MallLocation
        int Manager FK
    }
    Table_Category {
        int Id PK
        string Name
    }
    Table_Client {
        int Id PK
        string Email
        string Password
        string Name
        string Url
        int Category FK
    }
    Table_Store {
        int Id PK
        double Price
        string Picture
        int FloorNumber
        int StoreIn_AFloor_num
        double SquareMeter
        string Description
        string Status
        int Category1 FK
        int Category2 FK
        int Category3 FK
    }
    Table_Order {
        int Id PK
        int Client FK
        int Store FK
        string Note
        datetime Date
        double Price
        datetime RentalStartDate
        datetime RentalEndDate
        bool Confirmed
    }
    Table_Report {
        int Id PK
        int Order FK
        string Description
        datetime DateReport
        string ReportCategory
        string ReportStatus
        string PriorityLevel
        string Picture
        string ResolutionNote
    }
```

### Table Usage Profile

| Table | Primary Key | Foreign Keys | Read / Write Profile |
| :--- | :---: | :--- | :--- |
| `Table_Category` | `Id` | — | High reads · Low create/update · Rare delete |
| `Table_Client` | `Id` | `Category` → `Table_Category` | High read/create · Low update |
| `Table_Manager` | `Id` | — | High read/create · Low update |
| `Table_Mall` | `Id` | `Manager` → `Table_Manager` | High reads · Rare create (one-time setup) |
| `Table_Store` | `Id` | `Category1–3` → `Table_Category` | High reads · Rare create (auto-seeded) · Low update |
| `Table_Order` | `Id` | `Client`, `Store` | High read/create · Low update/delete |
| `Table_Report` | `Id` | `Order` → `Table_Order` | High read/create/update · Low-to-rare delete |

---

## 🌐 Routes & API Reference

### Blazor Page Routes (`16` Pages)

| Area | Route | Component | Intended Role |
| :--- | :--- | :--- | :--- |
| 🏠 Public & Auth | `/` | `Home.razor` | Guest / Manager / Client |
| 🔐 Auth & Profile | `/login` | `Login.razor` | Guest / Manager / Client |
| 🏗️ Setup | `/createmall` | `CreateMall.razor` | Manager (one-time) |
| 📊 Hub | `/managerHome` | `ManagerHome.razor` | Manager |
| 🧾 Leases | `/rents` | `ManagerRents.razor` | Manager |
| 🛠️ Complaints | `/reports` | `ManagerReports.razor` | Manager |
| 🏬 Mall Editor | `/updateStores` | `ManagerUpdate.razor` | Manager |
| 🛒 Tenant Portal | `/order` | `ClientAll.razor` | Client |
| 📈 Analytics | `/report/Column/{Year}` | `W_Column_MounthlyEarn.razor` | Manager |
| 🥧 Analytics | `/report/AllCharts` | `W_Rent_Available_C_P.razor` | Manager |
| 📊 Analytics | `/report/ReportCatStat` | `W_ReportCatStat.razor` | Manager |
| 📋 Report | `/report/stores` | `Z_List_Stores.razor` | Manager |
| 📋 Report | `/report/clients` | `Z_List_Clients.razor` | Manager |
| 📋 Report | `/report/detailed` | `Z_List_Detailed.razor` | Manager |
| 📋 Report | `/report/o_per_m` | `Z_List_O_PerMonth.razor` | Manager |
| 📋 Report | `/report/reports` | `Z_List_Reports.razor` | Manager |

<details>
<summary><b>🔌 Click to expand full REST API Endpoint Reference (<code>https://localhost:7160/api/*</code>)</b></summary>

| Controller | Method | Endpoint | Purpose |
| :--- | :---: | :--- | :--- |
| `CategoryController` | `GET` | `/api/Category` | List all categories |
| | `POST` | `/api/Category` | Create a new category |
| | `PUT` | `/api/Category/{id}` | Rename/update a category |
| | `DELETE` | `/api/Category/{id}` | Delete an unassigned category |
| `ClientsController` | `GET` | `/api/Clients` | List all clients |
| | `GET` | `/api/Clients/GetByEmail/{email}` | Fetch client by email |
| | `GET` | `/api/Clients/GetByPassword/{password}` | Validate/lookup client by password |
| | `GET` | `/api/Clients/GetByName/{name}` | Check/fetch client by company name |
| | `POST` | `/api/Clients` | Register a new client |
| | `PUT` | `/api/Clients/{id}` | Update client profile |
| `MallController` | `GET` | `/api/Mall` | Retrieve mall configuration |
| | `POST` | `/api/Mall` | Save mall & trigger store seeding |
| `ManagerController` | `GET` | `/api/Manager` | List managers |
| | `GET` | `/api/Manager/GetByEmail/{email}` | Fetch manager by email |
| | `GET` | `/api/Manager/GetByPassword/{password}` | Validate/lookup manager by password |
| | `POST` | `/api/Manager` | Register initial manager |
| | `PUT` | `/api/Manager/{id}` | Update manager email/password |
| `OrderController` | `GET` | `/api/Order` | List all lease orders (with joined Client & Store) |
| | `POST` | `/api/Order` | Submit a lease request |
| | `PUT` | `/api/Order/{id}` | Approve, reject, or edit a lease order |
| | `DELETE` | `/api/Order/{id}` | Withdraw an unconfirmed request |
| `ReportController` | `GET` | `/api/Report` | List all complaints (with joined Order, Client & Store) |
| | `POST` | `/api/Report` | Submit a new tenant complaint |
| | `PUT` | `/api/Report/{id}` | Update complaint status & resolution note |
| | `DELETE` | `/api/Report/{id}` | Delete a closed complaint |
| `StoreController` | `GET` | `/api/Store` | List all mall units (with joined Categories 1–3) |
| | `PUT` | `/api/Store/{id}` | Update store daily price, image & categories |

</details>

---

## 🔒 Validation & Business Rules

- **Strict Onboarding Sequence**: When no manager exists in the database, client sign-up is locked. Only after the manager registers and builds the mall in `/createmall` can tenants create accounts and browse storefronts.
- **Credential Rules**: Emails are validated via regex (`≤ 30` chars); manager names require English letters only (`≤ 20` chars); passwords enforce **8–18 characters** with at least one uppercase letter, lowercase letter, digit, and special character; uniqueness is verified across both managers and clients.
- **Custom Date Validators (`Clients.Model.Validation`)**:
  - `[DateNotInPast]` — prevents new orders from starting before today (bypassed for existing orders `Id > 0`).
  - `[DateAfter]` — reflection-based attribute ensuring `RentalEndDate > RentalStartDate`.
  - `[DateWithinYears(5)]` — caps lease duration at 5 years.
- **Lease Lifecycle Safeguards**: Minimum rental duration of **1 month**; edits/withdrawals allowed within **15 days** of creation while unconfirmed and conflict-free; approving one lease automatically marks competing pending orders for that store as rejected.
- **Pricing Integrity**: Updating a store's daily rate modifies only *future* lease requests — existing orders preserve their agreed `Price`.
- **Complaint & Upload Rules**: Max description length **500 chars** (max **15 chars** per word via `ValidateDescription`); resolution note up to **1,000 chars**; uploaded files checked for `image/*` MIME type, capped at **10 MB**, and saved with unique collision-safe filenames.

---

## 🚀 Getting Started

### Prerequisites
- **Visual Studio 2022** (with *ASP.NET and web development* workload) or the **.NET SDK** matching your solution's target framework
- **SQL Server Express LocalDB** (`(LocalDB)\MSSQLLocalDB`)
- Internet access for:
  - Font Awesome 6.4.2 CDN icons
  - Live company registration feed (`https://raw.githubusercontent.com/mvila/big-companies/master/data.json`)

### Setup & Run
1. **Clone the repository**
   ```bash
   git clone <your-repo-url>
   cd <your-repo-folder>
   ```
2. **Verify the LocalDB database**
   - Ensure `Db_Clients.mdf` sits inside the `Clients.Data` project directory (referenced dynamically by `_Dal.cs` via `Directory.GetParent(Environment.CurrentDirectory)`).
   - Make sure `Table_Category` is seeded with at least one non-gym category before running `/createmall` (`InsertStores` throws if no categories exist, and automatically creates `"Gym"` if `HasGym = true`).
3. **Configure Multiple Startup Projects in Visual Studio**
   - Right-click the Solution → **Properties** → **Multiple startup projects**.
   - Set **both** `Clients.API` and `Clients.Blazor` to **Start**.
   - Confirm `Clients.API` runs on **`https://localhost:7160`** (matching the service URL constants in `Clients.Blazor/Services/*Service.cs`).
4. **Launch & Explore**
   - Open `/` in your browser.
   - Register the **Mall Manager**, configure your mall plan in `/createmall`, then log out and register a **Client** (e.g., *Walmart*, *Verizon*, *Apple*) to test leasing, conflict prevention, and complaints!

> **Static Assets Note**: Floor map icons (`images/icons/...`), logo (`images/logos/logo3.png`), default store thumbnails (`regular.png`, `large.png`, `kiosk.png`, `gym.png`), and custom page stylesheets (`wwwroot/mainpagecss/*`, `wwwroot/otherpages/*`) must be present inside `Clients.Blazor/wwwroot/`. Uploaded store and complaint photos are persisted automatically under `wwwroot/Pictures/Stores` and `wwwroot/Pictures/Reports`.

---

## 🖼️ Screenshots

Add your captured app screenshots, UML diagrams, and ERD exports to `docs/screenshots/` and link them here:

| Manager Home & Create Mall | Interactive 2D Floor Map |
| :---: | :---: |
| *`docs/screenshots/create-mall.png`* | *`docs/screenshots/mall-map.png`* |

| Tenant Lease Request Flow | SVG Analytics & Printable Reports |
| :---: | :---: |
| *`docs/screenshots/client-order.png`* | *`docs/screenshots/analytics-charts.png`* |

---

## 📑 Full Engineering Documentation

This project is accompanied by a comprehensive **101-page System Analysis & Design Portfolio** (*תיק תיעוד פרויקט — ניהול קניון*), covering:
- Project Initiation Document & Organizational Structure
- Process / Activity Decomposition Tree
- UML Use-Case Diagrams
- Database Dictionary, Table Relationships & ERD
- Full Class & Form Hierarchy Diagrams
- Complete Screen Catalog, Visual Walkthrough & Field-Level Validation Specifications

---

## 🗺️ Future Enhancements & Security Roadmap

As an educational/portfolio full-stack project, RentBox intentionally keeps infrastructure lightweight. Recommended production upgrades include:

- [ ] **Password Hashing & Salting**: Replace plaintext password storage and lookup endpoints (`GetByPassword/{password}`) with **BCrypt / Argon2** hashing.
- [ ] **JWT Authentication & Server-Side RBAC**: Protect `Clients.API` routes with `[Authorize(Roles = ...)]` instead of client-side session-state checks alone.
- [ ] **Externalized Configuration**: Move `https://localhost:7160/api/...` base URLs and database connection strings into `appsettings.json`.
- [ ] **Real-Time Notifications**: Push instant lease approvals and complaint updates to tenants via **SignalR**.
- [ ] **Payment Gateway Integration**: Add billing invoices, recurring monthly charges, and automated overdue reminders.
- [ ] **Automated Test Suite**: Add unit tests (validation attributes, pricing, date conflict logic) and integration tests for API controllers.
- [ ] **Docker & SQL Server Containerization**: Package `Clients.API`, `Clients.Blazor`, and SQL Server for one-command deployment (`docker compose up`).

---

<div align="center">

### 👨‍💻 Author

**Emanuel Binyamin**

*Designed, engineered, documented, and built from scratch to turn real-world commercial mall management into a clean, interactive full-stack experience.*

[![Built with Love](https://img.shields.io/badge/Built_With-Passion_%26_C%23-E74C3C?style=flat-square)](#-about-the-project)
[![Made with Blazor](https://img.shields.io/badge/UI-Blazor_%26_Custom_SVG-512BD4?style=flat-square)](#4--analytics--printable-reports)

⭐ **If you found RentBox impressive or helpful, consider giving this repository a star!**

</div>
