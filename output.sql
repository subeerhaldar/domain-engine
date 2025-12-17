-- BASE DOMAIN SCHEMA
-- Generated Schema for Domain: Finance
-- Date: 16-12-2025 22:44:54

-- Entity: Account
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Account]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Account](
        [AccountId] uniqueidentifier NOT NULL,
        [AccountNumber] nvarchar(20) NOT NULL,
        [OwnerName] nvarchar(100) NOT NULL,
        [Balance] decimal(18,2) NOT NULL,
        [IsActive] bit NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_Account] PRIMARY KEY CLUSTERED ([AccountId] ASC)
    );
END
GO


IF OBJECT_ID('[dbo].[sp_GetAccounts]', 'P') IS NOT NULL DROP PROCEDURE [dbo].[sp_GetAccounts];
GO
CREATE PROCEDURE [dbo].[sp_GetAccounts]
AS
BEGIN
    SET NOCOUNT ON;
    SELECT * FROM [dbo].[Account];
END
GO


-- Entity: Transaction
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Transaction]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Transaction](
        [TransactionId] uniqueidentifier NOT NULL,
        [AccountId] uniqueidentifier NOT NULL,
        [Amount] decimal(18,2) NOT NULL,
        [Type] nvarchar(10) NOT NULL,
        [Timestamp] datetime2 NOT NULL,
        CONSTRAINT [PK_Transaction] PRIMARY KEY CLUSTERED ([TransactionId] ASC)
    );
END
GO


IF OBJECT_ID('[dbo].[sp_GetTransactions]', 'P') IS NOT NULL DROP PROCEDURE [dbo].[sp_GetTransactions];
GO
CREATE PROCEDURE [dbo].[sp_GetTransactions]
AS
BEGIN
    SET NOCOUNT ON;
    SELECT * FROM [dbo].[Transaction];
END
GO



-- TENANT SCHEMAS
-- Schema for Tenant: GoldCorp (Gold Corp International)
IF NOT EXISTS (SELECT * FROM sys.schemas WHERE name = 'GoldCorp')
BEGIN
    EXEC('CREATE SCHEMA [GoldCorp]')
END
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[GoldCorp].[Account]') AND type in (N'U'))
BEGIN
    CREATE TABLE [GoldCorp].[Account](
        [AccountId] uniqueidentifier NOT NULL,
        [AccountNumber] nvarchar(20) NOT NULL,
        [OwnerName] nvarchar(100) NOT NULL,
        [Balance] decimal(18,2) NOT NULL,
        [IsActive] bit NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_GoldCorp_Account] PRIMARY KEY CLUSTERED ([AccountId] ASC)
    );
END
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[GoldCorp].[Transaction]') AND type in (N'U'))
BEGIN
    CREATE TABLE [GoldCorp].[Transaction](
        [TransactionId] uniqueidentifier NOT NULL,
        [AccountId] uniqueidentifier NOT NULL,
        [Amount] decimal(18,2) NOT NULL,
        [Type] nvarchar(10) NOT NULL,
        [Timestamp] datetime2 NOT NULL,
        CONSTRAINT [PK_GoldCorp_Transaction] PRIMARY KEY CLUSTERED ([TransactionId] ASC)
    );
END
GO


-- Schema for Tenant: StartUpInc (Startup Inc.)
IF NOT EXISTS (SELECT * FROM sys.schemas WHERE name = 'StartUpInc')
BEGIN
    EXEC('CREATE SCHEMA [StartUpInc]')
END
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[StartUpInc].[Account]') AND type in (N'U'))
BEGIN
    CREATE TABLE [StartUpInc].[Account](
        [AccountId] uniqueidentifier NOT NULL,
        [AccountNumber] nvarchar(20) NOT NULL,
        [OwnerName] nvarchar(100) NOT NULL,
        [Balance] decimal(18,2) NOT NULL,
        [IsActive] bit NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_StartUpInc_Account] PRIMARY KEY CLUSTERED ([AccountId] ASC)
    );
END
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[StartUpInc].[Transaction]') AND type in (N'U'))
BEGIN
    CREATE TABLE [StartUpInc].[Transaction](
        [TransactionId] uniqueidentifier NOT NULL,
        [AccountId] uniqueidentifier NOT NULL,
        [Amount] decimal(18,2) NOT NULL,
        [Type] nvarchar(10) NOT NULL,
        [Timestamp] datetime2 NOT NULL,
        CONSTRAINT [PK_StartUpInc_Transaction] PRIMARY KEY CLUSTERED ([TransactionId] ASC)
    );
END
GO



