-- =====================================================================
-- BazaarHub - OOP2 Lab 09 Database Script (Role-Based Login & Session)
-- Student ID : 25-63194-3
-- Course     : CSC 2210 - Object Oriented Programming 2 (Fall 2026-27)
-- Server     : (localdb)\MSSQLLocalDB
-- Note       : Run this whole script once in Visual Studio SQL Server
--              Object Explorer or SSMS (Execute / Ctrl+Shift+E).
-- =====================================================================

USE master;
GO

IF DB_ID(N'BazaarHubLab09') IS NULL
    CREATE DATABASE BazaarHubLab09;
GO

USE BazaarHubLab09;
GO

IF OBJECT_ID(N'dbo.Shops', N'U') IS NOT NULL OR OBJECT_ID(N'dbo.Users', N'U') IS NOT NULL
BEGIN
    PRINT 'Setup skipped: Users or Shops table already exists in BazaarHubLab09.';
    RETURN;
END;
GO

SET XACT_ABORT ON;
BEGIN TRANSACTION;

-- 1. Users: stores all three roles with hashed passwords and constraints
CREATE TABLE dbo.Users
(
    UserId       INT            IDENTITY(1,1) NOT NULL,
    FullName     NVARCHAR(100)  NOT NULL,
    Username     NVARCHAR(50)   NOT NULL,
    PasswordHash NVARCHAR(64)   NOT NULL,
    Email        NVARCHAR(100)  NOT NULL,
    Phone        NVARCHAR(20)   NULL,
    Role         NVARCHAR(20)   NOT NULL,
    Status       NVARCHAR(20)   NOT NULL CONSTRAINT DF_Users_Status DEFAULT (N'Active'),
    CreatedAt    DATETIME       NOT NULL CONSTRAINT DF_Users_CreatedAt DEFAULT (GETDATE()),

    CONSTRAINT PK_Users          PRIMARY KEY (UserId),
    CONSTRAINT UQ_Users_Username UNIQUE (Username),
    CONSTRAINT UQ_Users_Email    UNIQUE (Email),
    CONSTRAINT CK_Users_Role     CHECK (Role IN (N'SuperAdmin', N'ShopOwner', N'Customer')),
    CONSTRAINT CK_Users_Status   CHECK (Status IN (N'Active', N'Pending', N'Suspended'))
);

-- 2. Shops: every ShopOwner owns exactly one shop (1-to-1 with Users)
CREATE TABLE dbo.Shops
(
    ShopId    INT           IDENTITY(1,1) NOT NULL,
    OwnerId   INT           NOT NULL,
    ShopName  NVARCHAR(100) NOT NULL,
    Location  NVARCHAR(100) NOT NULL,
    CreatedAt DATETIME      NOT NULL CONSTRAINT DF_Shops_CreatedAt DEFAULT (GETDATE()),

    CONSTRAINT PK_Shops       PRIMARY KEY (ShopId),
    CONSTRAINT UQ_Shops_Owner UNIQUE (OwnerId),
    CONSTRAINT FK_Shops_Users FOREIGN KEY (OwnerId) REFERENCES dbo.Users(UserId)
);

-- Seed accounts (password for every sample user is: 1234)
-- SHA-256("1234") = 03ac674216f3e15c761ee1a5e255f067953623c8b388b4459e13f978d7c846f4
DECLARE @h NVARCHAR(64) = N'03ac674216f3e15c761ee1a5e255f067953623c8b388b4459e13f978d7c846f4';

INSERT INTO dbo.Users (FullName, Username, PasswordHash, Email, Phone, Role, Status) VALUES
 (N'System Administrator', N'admin',   @h, N'admin@bazaarhub.bd',   N'01700000001', N'SuperAdmin', N'Active'),
 (N'Rafiqul Islam',        N'rafiq',   @h, N'rafiq@gadgetpoint.bd', N'01711223344', N'ShopOwner',  N'Active'),
 (N'Fatema Begum',         N'fatema',  @h, N'fatema@sylhetcraft.bd',N'01722334455', N'ShopOwner',  N'Active'),
 (N'Tamim Chowdhury',      N'tamim',   @h, N'tamim@mangomart.bd',   N'01733445566', N'ShopOwner',  N'Pending'),
 (N'Mehedi Hasan',         N'mehedi',  @h, N'mehedi@mail.com',      N'01811223344', N'Customer',   N'Active'),
 (N'Farhana Akter',        N'farhana', @h, N'farhana@mail.com',     N'01822334455', N'Customer',   N'Active'),
 (N'Rakib Ahmed',          N'rakib',   @h, N'rakib@mail.com',       N'01911223344', N'Customer',   N'Suspended');

INSERT INTO dbo.Shops (OwnerId, ShopName, Location) VALUES
 (2, N'Gadget Point',        N'Dhaka'),
 (3, N'Sylhet Craft House',  N'Sylhet'),
 (4, N'Rajshahi Mango Mart', N'Rajshahi');

COMMIT TRANSACTION;
GO

-- Verify seeded records (no plain-text password visible)
SELECT u.UserId, u.FullName, u.Username, u.Role, u.Status, s.ShopName, u.PasswordHash
FROM dbo.Users u
LEFT JOIN dbo.Shops s ON s.OwnerId = u.UserId
ORDER BY u.UserId;
GO
