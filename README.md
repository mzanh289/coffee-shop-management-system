# ☕ Coffee Shop Management System (Quản Lý Quán Cà Phê)

System for managing coffee shop operations built with **C# WinForms**, **ADO.NET**, and **SQL Server**, featuring modern UI components and real-time revenue analytics.

---

## 📌 Table of Contents
- [Overview](#-overview)
- [Tech Stack & Libraries](#-tech-stack--libraries)
- [System Architecture](#-system-architecture)
- [Key Features](#-key-features)
- [Database Configuration](#-database-configuration)
- [Getting Started](#-getting-started)
- [Project Structure](#-project-structure)

---

## 📖 Overview
The **Coffee Management System** is a desktop application designed to streamline daily coffee shop operations including point-of-sale (POS) ordering, menu & dish management, stock tracking, customer and staff management, billing, QR payments, and financial reporting with interactive charts.

---

## 🛠 Tech Stack & Libraries

- **Language & Framework**: C# (.NET Framework 4.7.2, Windows Forms)
- **Data Access Layer**: ADO.NET (Raw SQL Queries & Stored Procedures with Transaction Support)
- **Database**: Microsoft SQL Server (`CafeManagementV0`)
- **UI Components**: 
  - [Guna.UI2.WinForms](https://guna-ui.com/) (Modern controls, rounded buttons, cards)
  - [FontAwesome.Sharp](https://github.com/awesome-inc/FontAwesome.Sharp) (Icons)
  - [SATAUiFramework](https://www.nuget.org/packages/SATAUiFramework/)
- **Data Visualization**: 
  - LiveCharts & GeoJsonLiveCharts (Daily profit & sales analytics)
- **Serialization**: Newtonsoft.Json

---

## 🏗 System Architecture

The application adopts a **3-Tier Architecture** (DAL - BLL - Presentation / DTO) for clear separation of concerns and maintainability:

```
  ┌─────────────────────────────────────────────────────────┐
  │                   Presentation Layer                    │
  │        (UICoffee: Forms, UserControls, Dialogs)         │
  └───────────────────────────┬─────────────────────────────┘
                              │
  ┌───────────────────────────▼─────────────────────────────┐
  │                  Business Logic Layer                   │
  │         (ADO.NET/BLL: BL_Menu, BL_Order, etc.)         │
  └───────────────────────────┬─────────────────────────────┘
                              │
  ┌───────────────────────────▼─────────────────────────────┐
  │                    Data Access Layer                    │
  │       (ADO.NET/DAL: DB_Main, MenuDAL, UsersDAL)        │
  └───────────────────────────┬─────────────────────────────┘
                              │
  ┌───────────────────────────▼─────────────────────────────┐
  │                    Database (SQL Server)                │
  │                      (CafeManagementV0)                 │
  └─────────────────────────────────────────────────────────┘
```

---

## ✨ Key Features

1. 🔐 **Authentication & Access Control**
   - User Login and Registration (Signup).
   - Multi-role support (Admin, Staff, Customer).
   - Profile management and account editing.

2. 🛒 **Point of Sale (POS) & Ordering**
   - Interactive item grid with category filtering.
   - Dynamic cart calculation, total price summary.
   - Integrated QR Code generation for payment (`Qr.cs`).
   - Detailed Bill preview and printing (`Bill.cs`).

3. 🍨 **Menu & Inventory Management (`ManageDishes`)**
   - Add, edit, update, or remove menu items and products.
   - Real-time inventory check and quantity updates upon order completion.

4. 👥 **Staff & Customer Management (`User` & `Customer`)**
   - Staff list overview, detailed profile views, and permission edits.
   - Customer profile tracking and loyalty history.

5. 📜 **Order History & Transactions (`History`)**
   - Detailed history logs of completed orders.
   - Search and inspect individual order items.

6. 📊 **Financial Analytics & Dashboard (`Home`)**
   - Live revenue and profit chart visualizations using **LiveCharts**.
   - Daily profit summaries (`DailyProfitBLL`, `DailyProfitDAL`).

---

## ⚙ Database Configuration

By default, the application connects to a local SQL Server database specified in `DB_Main.cs`:

```csharp
public string ConnStr = "Data Source=(local);Initial Catalog=CafeManagementV0;Integrated Security=True";
```

> ⚠️ **Note**: Ensure Microsoft SQL Server is installed and running, and that the database named `CafeManagementV0` is created.

---

## 🚀 Getting Started

### Prerequisites
- **Visual Studio 2019 / 2022** with **.NET Desktop Development** workload installed.
- **.NET Framework 4.7.2 SDK**.
- **Microsoft SQL Server** (Express or Developer edition).

### Running the Application
1. Clone or download the repository.
2. Open `MangageCoffee.sln` in Visual Studio.
3. Restore NuGet packages:
   - Right-click Solution -> **Restore NuGet Packages**.
4. Set up your local database:
   - Ensure SQL Server is accessible at `(local)`.
   - Create and populate the `CafeManagementV0` database.
5. Set `MangageCoffee` as Startup Project and press **F5** to build and run.

---

## 📁 Project Structure

```
MangageCoffee/
├── MangageCoffee.sln                # Visual Studio Solution File
└── MangageCoffee/
    ├── ADO.NET/                     # Data Access Layer & Business Logic
    │   ├── BLL/                     # Business Logic Layer (BL_Menu, BL_Order, UsersBLL...)
    │   └── DAL/                     # Data Access Layer (DB_Main, ProductDAL, UsersDAL...)
    ├── DTO/                         # Data Transfer Objects (OrderDTO, UsersDTO, CustomerDTO...)
    ├── UICoffee/                    # User Interface Components
    │   ├── Customer/                # Customer views & info
    │   ├── History/                 # Order history forms
    │   ├── Home/                    # Main dashboard & live charts
    │   ├── Login/                   # Login & Signup screens
    │   ├── ManageDishes/            # Product & Dish management
    │   ├── Menu/                    # Ordering UI & menu items
    │   ├── Untils/                  # Utilities (Bill generation, QR payment)
    │   └── User/                    # User & Staff administration
    ├── App.config                   # Application Configuration
    └── packages.config              # NuGet dependencies
```

---

## 📝 License
This project was developed for educational purposes as part of the Windows Programming course.
