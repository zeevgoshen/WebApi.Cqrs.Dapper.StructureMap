-- Create database
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'CustomerDb')
BEGIN
    CREATE DATABASE CustomerDb;
END
GO

USE CustomerDb;
GO

-- Recreate Customers table
IF OBJECT_ID('dbo.Customers', 'U') IS NOT NULL
    DROP TABLE dbo.Customers;
GO

CREATE TABLE dbo.Customers (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    FirstName NVARCHAR(100) NOT NULL,
    LastName NVARCHAR(100) NOT NULL,
    Email NVARCHAR(200) NULL
);
GO

-- sp_CreateCustomer
IF OBJECT_ID('dbo.sp_CreateCustomer', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_CreateCustomer;
GO

CREATE PROCEDURE dbo.sp_CreateCustomer
    @FirstName NVARCHAR(100),
    @LastName NVARCHAR(100),
    @Email NVARCHAR(200) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.Customers (FirstName, LastName, Email)
    VALUES (@FirstName, @LastName, @Email);
    SELECT CAST(SCOPE_IDENTITY() AS INT) AS NewId;
END
GO

-- sp_GetCustomerById
IF OBJECT_ID('dbo.sp_GetCustomerById', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_GetCustomerById;
GO

CREATE PROCEDURE dbo.sp_GetCustomerById
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT Id, FirstName, LastName, Email
    FROM dbo.Customers
    WHERE Id = @Id;
END
GO
