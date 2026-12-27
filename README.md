# BazaarHub — Role-Based Login & Session Management (OOP2 Lab 09)

**Student Name:** Fatema Rahman Anha  
**Student ID:** `25-63194-3`  
**Course:** CSC 2210 — Object Oriented Programming 2 (Fall 2026–2027)  
**Institution:** American International University–Bangladesh (AIUB)  
**Tech Stack:** C# (.NET Framework 4.8), Windows Forms, Microsoft SQL Server LocalDB (ADO.NET)

## Overview
**BazaarHub** is a role-based authentication, registration, and session management Windows Forms application built for **CSC 2210 OOP2 Lab 09** (*Login, Registration, Roles, and Security*). It routes three roles—**Super Admin**, **Shop Owner**, and **Customer**—to dedicated dashboards using OOP abstraction, inheritance, and polymorphism, backed by a normalized SQL Server database (`BazaarHubLab09`) with parameterized ADO.NET queries and SHA-256 password hashing.

## Key Features
- **Role-Based Login (`Forms/LoginForm.cs`):** Authenticates against `BazaarHubLab09` using parameterized SQL (`@username`, `@hash`), enforces a 3-attempt lockout, provides a Show Password toggle, includes a database connection test, and blocks `Pending` or `Suspended` accounts.
- **Polymorphic User Hierarchy (`Models/User.cs`):** Abstract `User` base class with `SuperAdmin`, `ShopOwner`, and `Customer` subclasses overriding `Role` and `CreateDashboard()`.
- **Session Management (`Utils/Session.cs`):** Tracks `Session.CurrentUser` across active forms and clears session state on logout.
- **Validated Registration (`Forms/RegisterForm.cs`, `Utils/Validator.cs`):** Regex and `ErrorProvider` validation with live duplicate username/email checks. Customers become `Active` immediately; Shop Owners start as `Pending` (with shop details saved in `dbo.Shops`) until approved by the Super Admin.
- **Super Admin Dashboard (`Forms/SuperAdminForm.cs`):** Keyword search, Role & Status dropdown filters, status row color-coding, Approve/Activate and Suspend controls with confirmation dialogs, and Super Admin protection.
- **SQL Injection Demo (`Forms/InjectionDemoForm.cs`):** Side-by-side comparison of unsafe string concatenation versus safe parameterized SQL execution.

## Database Schema (`25-63194-3/Database/Schema.sql` — `BazaarHubLab09`)
- **`dbo.Users`:** `UserId` (PK, IDENTITY), `FullName`, `Username` (UQ), `PasswordHash` (SHA-256), `Email` (UQ), `Phone`, `Role` (`SuperAdmin`, `ShopOwner`, `Customer`), `Status` (`Active`, `Pending`, `Suspended`), `CreatedAt`.
- **`dbo.Shops`:** `ShopId` (PK, IDENTITY), `OwnerId` (FK → `dbo.Users.UserId`, UQ — 1:0..1 relationship), `ShopName`, `Location`, `CreatedAt`.

## Seed Test Accounts (Password for all: `1234`)
| Role | Full Name | Username | Email | Status | Shop |
| :--- | :--- | :--- | :--- | :--- | :--- |
| SuperAdmin | System Administrator | `admin` | `admin@bazaarhub.bd` | Active | — |
| ShopOwner | Rafiqul Islam | `rafiq` | `rafiq@gadgetpoint.bd` | Active | Gadget Point (Dhaka) |
| ShopOwner | Fatema Begum | `fatema` | `fatema@sylhetcraft.bd` | Active | Sylhet Craft House (Sylhet) |
| ShopOwner | Tamim Chowdhury | `tamim` | `tamim@mangomart.bd` | Pending | Rajshahi Mango Mart (Rajshahi) |
| Customer | Mehedi Hasan | `mehedi` | `mehedi@mail.com` | Active | — |
| Customer | Farhana Akter | `farhana` | `farhana@mail.com` | Active | — |
| Customer | Rakib Ahmed | `rakib` | `rakib@mail.com` | Suspended | — |

## How to Run
1. Execute **`25-63194-3/Database/Schema.sql`** once in SSMS or Visual Studio SQL Server Object Explorer (`(localdb)\MSSQLLocalDB`) to create `BazaarHubLab09`.
2. Verify the `BazaarHubDB` connection string in **`25-63194-3/App.config`**.
3. Open **`25-63194-3/25-63194-3.sln`** in Visual Studio and press **F5**.
4. 
