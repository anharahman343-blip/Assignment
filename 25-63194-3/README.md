# BazaarHub — Role-Based Login & Session Management (OOP2 Lab 09)

**Student ID:** `25-63194-3`  
**Course:** CSC 2210 — Object Oriented Programming 2 (Fall 2026–27)  
**Institution:** American International University-Bangladesh (AIUB)  
**Tech Stack:** C#, Windows Forms, .NET Framework 4.8, SQL Server LocalDB (ADO.NET)

## Overview

**BazaarHub** is a role-based authentication, registration, and session management desktop application built for OOP2 Lab 09 (*Login, Registration, Roles and Security*). It connects three user roles—**Super Admin**, **Shop Owner**, and **Customer**—to their own dashboards using OOP inheritance and polymorphism, backed by a normalized SQL Server database (`BazaarHubLab09`) with parameterized queries and SHA-256 password hashing.

## Key Features

- **Role-Based Login (`LoginForm`):** Authenticates against SQL Server using parameterized queries (`@username`, `@hash`). Enforces a 3-attempt lockout, supports a Show Password toggle, includes a **Test Database Connection** link, and blocks `Pending` and `Suspended` users with clear messages.
- **OOP Polymorphic Dashboards (`Models/User.cs`):** Abstract `User` base class with `SuperAdmin`, `ShopOwner`, and `Customer` subclasses overriding `Role` and `CreateDashboard()`.
- **Global Session Management (`Utils/Session.cs`):** Stores the authenticated user in `Session.CurrentUser` across forms and clears it on sign-out, returning to a cleared `LoginForm`.
- **Validated Registration (`RegisterForm`):** Full `ErrorProvider` + Regex validation (`Utils/Validator.cs`), live duplicate username/email checks via `ExecuteScalar`, and role-based activation:
  - **Customer:** `Active` immediately (can log in right away).
  - **ShopOwner:** `Pending` until approved by the Super Admin (shop name and location required).
- **Super Admin Dashboard (`SuperAdminForm`):** Real-time keyword search, Role & Status `ComboBox` filters, Reset button, row color-coding (`Pending` = yellow, `Suspended` = light red), Approve/Activate and Suspend actions with confirmation dialogs, and protection against modifying the Super Admin account.
- **SQL Injection Demo (`InjectionDemoForm`):** Side-by-side comparison of unsafe string concatenation (previewed for illustration) vs. live parameterized SQL execution (`@username`, `@hash`).

## OOP Design

| Concept | Implementation |
|---|---|
| **Abstraction** | `abstract class User` with `abstract string Role` and `abstract Form CreateDashboard()` |
| **Encapsulation** | Private fields/helpers, `private set` properties on `User` subclasses, centralized `DbHelper` and `UserRepository` |
| **Inheritance** | `SuperAdmin : User`, `ShopOwner : User`, `Customer : User` |
| **Polymorphism** | `LoginForm` calls `user.CreateDashboard()` without `if-else` chains on the role string |

## Project Structure

```text
25-63194-3/
├── 25-63194-3.sln
├── 25-63194-3.csproj
├── App.config
├── Program.cs
├── Database/
│   └── Schema.sql
├── Data/
│   ├── DbHelper.cs
│   └── UserRepository.cs
├── Models/
│   └── User.cs
├── Utils/
│   ├── PasswordHasher.cs
│   ├── Session.cs
│   └── Validator.cs
├── Forms/
│   ├── LoginForm.cs / LoginForm.Designer.cs
│   ├── RegisterForm.cs / RegisterForm.Designer.cs
│   ├── SuperAdminForm.cs / SuperAdminForm.Designer.cs
│   ├── ShopOwnerForm.cs / ShopOwnerForm.Designer.cs
│   ├── CustomerForm.cs / CustomerForm.Designer.cs
│   └── InjectionDemoForm.cs / InjectionDemoForm.Designer.cs
├── .gitignore
└── README.md
```

## Database Schema (`Database/Schema.sql`)

Database name: **`BazaarHubLab09`** (3NF normalized)

- **`dbo.Users`:** `UserId` (PK, IDENTITY), `FullName`, `Username` (UNIQUE), `PasswordHash` (`NVARCHAR(64)` SHA-256), `Email` (UNIQUE), `Phone` (nullable), `Role` (CHECK: `SuperAdmin`, `ShopOwner`, `Customer`), `Status` (CHECK: `Active`, `Pending`, `Suspended`), `CreatedAt` (DEFAULT `GETDATE()`).
- **`dbo.Shops`:** `ShopId` (PK, IDENTITY), `OwnerId` (UNIQUE FK -> `dbo.Users.UserId`), `ShopName`, `Location`, `CreatedAt`.

## Demo Accounts

All sample accounts use the classroom password **`1234`** (stored as SHA-256 hash `03ac674216f3e15c761ee1a5e255f067953623c8b388b4459e13f978d7c846f4`):

| Username | Role | Status | Shop |
|---|---|---|---|
| `admin` | SuperAdmin | Active | — |
| `rafiq` | ShopOwner | Active | Gadget Point (Dhaka) |
| `fatema` | ShopOwner | Active | Sylhet Craft House (Sylhet) |
| `tamim` | ShopOwner | Pending | Rajshahi Mango Mart (Rajshahi) |
| `mehedi` | Customer | Active | — |
| `farhana` | Customer | Active | — |
| `rakib` | Customer | Suspended | — |

## How to Run

1. Open **Visual Studio 2022** (with *.NET desktop development* and *Data storage and processing* workloads).
2. Open **View → SQL Server Object Explorer**, connect to `(localdb)\MSSQLLocalDB` (Windows Authentication), open **New Query**, paste **`Database/Schema.sql`**, and click **Execute**.
3. Open **`25-63194-3.sln`** in Visual Studio.
4. Press **Ctrl+Shift+B** (Build Solution), then **F5** to run.

## Screenshots

> Add your captured screenshots in a `screenshots/` folder and update the links below before submitting:

- `screenshots/login.png` — Sign In screen
- `screenshots/register.png` — Registration with validation errors
- `screenshots/superadmin.png` — Super Admin dashboard with filters
- `screenshots/shopowner.png` — Shop Owner dashboard
- `screenshots/customer.png` — Customer dashboard
- `screenshots/injection_demo.png` — SQL Injection demo comparison
