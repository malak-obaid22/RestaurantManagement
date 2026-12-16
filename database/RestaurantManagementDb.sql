-- Restaurant Management System: full database script (schema + seed data).
-- Made from the EF Core migrations with: dotnet ef migrations script --idempotent
-- Safe to run more than once: each migration step is skipped if it was already applied.
-- How to use: create an empty database (for example RestaurantManagementDb), open this file in SSMS
-- with that database selected and press Execute. Or: sqlcmd -S <server> -d RestaurantManagementDb -i RestaurantManagementDb.sql
-- The API can also build the database by itself (Database:MigrateOnStartup = true in appsettings.json).

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215215913_InitialCreate'
)
BEGIN
    CREATE SEQUENCE [OrderNumbers] START WITH 4 INCREMENT BY 1 NO MINVALUE NO MAXVALUE NO CYCLE;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215215913_InitialCreate'
)
BEGIN
    CREATE TABLE [Categories] (
        [Id] int NOT NULL IDENTITY,
        [Name] nvarchar(60) NOT NULL,
        [Description] nvarchar(250) NULL,
        [DisplayOrder] int NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        CONSTRAINT [PK_Categories] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215215913_InitialCreate'
)
BEGIN
    CREATE TABLE [DiningTables] (
        [Id] int NOT NULL IDENTITY,
        [Number] int NOT NULL,
        [Seats] int NOT NULL,
        [Location] nvarchar(40) NOT NULL,
        [Status] nvarchar(20) NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        CONSTRAINT [PK_DiningTables] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_DiningTables_Seats] CHECK ([Seats] > 0)
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215215913_InitialCreate'
)
BEGIN
    CREATE TABLE [Roles] (
        [Id] int NOT NULL IDENTITY,
        [Name] nvarchar(50) NOT NULL,
        [Description] nvarchar(250) NULL,
        [IsSystem] bit NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        CONSTRAINT [PK_Roles] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215215913_InitialCreate'
)
BEGIN
    CREATE TABLE [Suppliers] (
        [Id] int NOT NULL IDENTITY,
        [Name] nvarchar(100) NOT NULL,
        [ContactName] nvarchar(100) NULL,
        [Phone] nvarchar(20) NOT NULL,
        [Email] nvarchar(150) NULL,
        [Address] nvarchar(250) NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        CONSTRAINT [PK_Suppliers] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215215913_InitialCreate'
)
BEGIN
    CREATE TABLE [MenuItems] (
        [Id] int NOT NULL IDENTITY,
        [Name] nvarchar(100) NOT NULL,
        [Description] nvarchar(500) NULL,
        [Price] decimal(10,2) NOT NULL,
        [IsAvailable] bit NOT NULL,
        [PreparationMinutes] int NOT NULL,
        [CategoryId] int NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        CONSTRAINT [PK_MenuItems] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_MenuItems_PreparationMinutes] CHECK ([PreparationMinutes] >= 0),
        CONSTRAINT [CK_MenuItems_Price] CHECK ([Price] > 0),
        CONSTRAINT [FK_MenuItems_Categories_CategoryId] FOREIGN KEY ([CategoryId]) REFERENCES [Categories] ([Id]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215215913_InitialCreate'
)
BEGIN
    CREATE TABLE [Users] (
        [Id] int NOT NULL IDENTITY,
        [FullName] nvarchar(100) NOT NULL,
        [Email] nvarchar(150) NOT NULL,
        [PasswordHash] nvarchar(256) NOT NULL,
        [IsActive] bit NOT NULL,
        [RoleId] int NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        CONSTRAINT [PK_Users] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Users_Roles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [Roles] ([Id]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215215913_InitialCreate'
)
BEGIN
    CREATE TABLE [Ingredients] (
        [Id] int NOT NULL IDENTITY,
        [Name] nvarchar(80) NOT NULL,
        [Unit] nvarchar(20) NOT NULL,
        [StockQuantity] decimal(12,3) NOT NULL,
        [ReorderLevel] decimal(12,3) NOT NULL,
        [CostPerUnit] decimal(10,2) NOT NULL,
        [SupplierId] int NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        CONSTRAINT [PK_Ingredients] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_Ingredients_ReorderLevel] CHECK ([ReorderLevel] >= 0),
        CONSTRAINT [CK_Ingredients_Stock] CHECK ([StockQuantity] >= 0),
        CONSTRAINT [FK_Ingredients_Suppliers_SupplierId] FOREIGN KEY ([SupplierId]) REFERENCES [Suppliers] ([Id]) ON DELETE SET NULL
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215215913_InitialCreate'
)
BEGIN
    CREATE TABLE [Customers] (
        [Id] int NOT NULL IDENTITY,
        [FullName] nvarchar(100) NOT NULL,
        [Phone] nvarchar(20) NOT NULL,
        [Email] nvarchar(150) NULL,
        [LoyaltyPoints] int NOT NULL,
        [UserId] int NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        CONSTRAINT [PK_Customers] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_Customers_LoyaltyPoints] CHECK ([LoyaltyPoints] >= 0),
        CONSTRAINT [FK_Customers_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE SET NULL
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215215913_InitialCreate'
)
BEGIN
    CREATE TABLE [Employees] (
        [Id] int NOT NULL IDENTITY,
        [Position] nvarchar(60) NOT NULL,
        [Phone] nvarchar(20) NOT NULL,
        [MonthlySalary] decimal(12,2) NOT NULL,
        [HireDate] datetime2 NOT NULL,
        [UserId] int NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        CONSTRAINT [PK_Employees] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_Employees_Salary] CHECK ([MonthlySalary] >= 0),
        CONSTRAINT [FK_Employees_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215215913_InitialCreate'
)
BEGIN
    CREATE TABLE [RefreshTokens] (
        [Id] int NOT NULL IDENTITY,
        [TokenHash] nvarchar(128) NOT NULL,
        [ExpiresAt] datetime2 NOT NULL,
        [RevokedAt] datetime2 NULL,
        [ReplacedById] int NULL,
        [UserId] int NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        CONSTRAINT [PK_RefreshTokens] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_RefreshTokens_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215215913_InitialCreate'
)
BEGIN
    CREATE TABLE [MenuItemIngredients] (
        [MenuItemId] int NOT NULL,
        [IngredientId] int NOT NULL,
        [QuantityRequired] decimal(10,3) NOT NULL,
        CONSTRAINT [PK_MenuItemIngredients] PRIMARY KEY ([MenuItemId], [IngredientId]),
        CONSTRAINT [CK_MenuItemIngredients_Quantity] CHECK ([QuantityRequired] > 0),
        CONSTRAINT [FK_MenuItemIngredients_Ingredients_IngredientId] FOREIGN KEY ([IngredientId]) REFERENCES [Ingredients] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_MenuItemIngredients_MenuItems_MenuItemId] FOREIGN KEY ([MenuItemId]) REFERENCES [MenuItems] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215215913_InitialCreate'
)
BEGIN
    CREATE TABLE [Orders] (
        [Id] int NOT NULL IDENTITY,
        [OrderNumber] nvarchar(30) NOT NULL,
        [Type] nvarchar(20) NOT NULL,
        [Status] nvarchar(20) NOT NULL,
        [Notes] nvarchar(500) NULL,
        [Subtotal] decimal(12,2) NOT NULL,
        [Tax] decimal(12,2) NOT NULL,
        [Total] decimal(12,2) NOT NULL,
        [CustomerId] int NULL,
        [DiningTableId] int NULL,
        [CreatedByUserId] int NOT NULL,
        [RowVersion] rowversion NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        CONSTRAINT [PK_Orders] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_Orders_Total] CHECK ([Total] >= 0),
        CONSTRAINT [FK_Orders_Customers_CustomerId] FOREIGN KEY ([CustomerId]) REFERENCES [Customers] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Orders_DiningTables_DiningTableId] FOREIGN KEY ([DiningTableId]) REFERENCES [DiningTables] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Orders_Users_CreatedByUserId] FOREIGN KEY ([CreatedByUserId]) REFERENCES [Users] ([Id]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215215913_InitialCreate'
)
BEGIN
    CREATE TABLE [Reservations] (
        [Id] int NOT NULL IDENTITY,
        [ReservedFor] datetime2 NOT NULL,
        [PartySize] int NOT NULL,
        [Status] nvarchar(20) NOT NULL,
        [Notes] nvarchar(500) NULL,
        [CustomerId] int NOT NULL,
        [DiningTableId] int NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        CONSTRAINT [PK_Reservations] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_Reservations_PartySize] CHECK ([PartySize] > 0),
        CONSTRAINT [FK_Reservations_Customers_CustomerId] FOREIGN KEY ([CustomerId]) REFERENCES [Customers] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Reservations_DiningTables_DiningTableId] FOREIGN KEY ([DiningTableId]) REFERENCES [DiningTables] ([Id]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215215913_InitialCreate'
)
BEGIN
    CREATE TABLE [OrderItems] (
        [Id] int NOT NULL IDENTITY,
        [OrderId] int NOT NULL,
        [MenuItemId] int NOT NULL,
        [Quantity] int NOT NULL,
        [UnitPrice] decimal(10,2) NOT NULL,
        [Notes] nvarchar(200) NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        CONSTRAINT [PK_OrderItems] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_OrderItems_Quantity] CHECK ([Quantity] > 0),
        CONSTRAINT [FK_OrderItems_MenuItems_MenuItemId] FOREIGN KEY ([MenuItemId]) REFERENCES [MenuItems] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_OrderItems_Orders_OrderId] FOREIGN KEY ([OrderId]) REFERENCES [Orders] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215215913_InitialCreate'
)
BEGIN
    CREATE TABLE [Payments] (
        [Id] int NOT NULL IDENTITY,
        [Amount] decimal(12,2) NOT NULL,
        [Method] nvarchar(20) NOT NULL,
        [PaidAt] datetime2 NOT NULL,
        [Reference] nvarchar(100) NULL,
        [PointsAwarded] int NOT NULL,
        [OrderId] int NOT NULL,
        [ReceivedByUserId] int NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        CONSTRAINT [PK_Payments] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_Payments_Amount] CHECK ([Amount] > 0),
        CONSTRAINT [CK_Payments_PointsAwarded] CHECK ([PointsAwarded] >= 0),
        CONSTRAINT [FK_Payments_Orders_OrderId] FOREIGN KEY ([OrderId]) REFERENCES [Orders] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Payments_Users_ReceivedByUserId] FOREIGN KEY ([ReceivedByUserId]) REFERENCES [Users] ([Id]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215215913_InitialCreate'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CreatedAt', N'Description', N'DisplayOrder', N'Name', N'UpdatedAt') AND [object_id] = OBJECT_ID(N'[Categories]'))
        SET IDENTITY_INSERT [Categories] ON;
    EXEC(N'INSERT INTO [Categories] ([Id], [CreatedAt], [Description], [DisplayOrder], [Name], [UpdatedAt])
    VALUES (1, ''2026-12-01T08:00:00.0000000Z'', N''Cold and hot mezze'', 1, N''Starters'', NULL),
    (2, ''2026-12-01T08:00:00.0000000Z'', N''Traditional home style plates'', 2, N''Main Dishes'', NULL),
    (3, ''2026-12-01T08:00:00.0000000Z'', N''Charcoal grilled meat and chicken'', 3, N''Grills'', NULL),
    (4, ''2026-12-01T08:00:00.0000000Z'', N''Sweets'', 4, N''Desserts'', NULL),
    (5, ''2026-12-01T08:00:00.0000000Z'', N''Hot and cold drinks'', 5, N''Drinks'', NULL)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CreatedAt', N'Description', N'DisplayOrder', N'Name', N'UpdatedAt') AND [object_id] = OBJECT_ID(N'[Categories]'))
        SET IDENTITY_INSERT [Categories] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215215913_InitialCreate'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CreatedAt', N'Email', N'FullName', N'LoyaltyPoints', N'Phone', N'UpdatedAt', N'UserId') AND [object_id] = OBJECT_ID(N'[Customers]'))
        SET IDENTITY_INSERT [Customers] ON;
    EXEC(N'INSERT INTO [Customers] ([Id], [CreatedAt], [Email], [FullName], [LoyaltyPoints], [Phone], [UpdatedAt], [UserId])
    VALUES (2, ''2026-12-01T08:00:00.0000000Z'', N''omar.saleh@example.com'', N''Omar Saleh'', 174, N''0599000002'', NULL, NULL),
    (3, ''2026-12-01T08:00:00.0000000Z'', NULL, N''Rana Khoury'', 0, N''0599000003'', NULL, NULL),
    (4, ''2026-12-01T08:00:00.0000000Z'', N''yousef.n@example.com'', N''Yousef Nasser'', 20, N''0599000004'', NULL, NULL)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CreatedAt', N'Email', N'FullName', N'LoyaltyPoints', N'Phone', N'UpdatedAt', N'UserId') AND [object_id] = OBJECT_ID(N'[Customers]'))
        SET IDENTITY_INSERT [Customers] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215215913_InitialCreate'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CreatedAt', N'Location', N'Number', N'Seats', N'Status', N'UpdatedAt') AND [object_id] = OBJECT_ID(N'[DiningTables]'))
        SET IDENTITY_INSERT [DiningTables] ON;
    EXEC(N'INSERT INTO [DiningTables] ([Id], [CreatedAt], [Location], [Number], [Seats], [Status], [UpdatedAt])
    VALUES (1, ''2026-12-01T08:00:00.0000000Z'', N''Indoor'', 1, 2, N''Available'', NULL),
    (2, ''2026-12-01T08:00:00.0000000Z'', N''Indoor'', 2, 2, N''Available'', NULL),
    (3, ''2026-12-01T08:00:00.0000000Z'', N''Indoor'', 3, 4, N''Available'', NULL),
    (4, ''2026-12-01T08:00:00.0000000Z'', N''Indoor'', 4, 4, N''Occupied'', NULL),
    (5, ''2026-12-01T08:00:00.0000000Z'', N''Terrace'', 5, 4, N''Available'', NULL),
    (6, ''2026-12-01T08:00:00.0000000Z'', N''Terrace'', 6, 6, N''Available'', NULL),
    (7, ''2026-12-01T08:00:00.0000000Z'', N''VIP'', 7, 8, N''Available'', NULL),
    (8, ''2026-12-01T08:00:00.0000000Z'', N''VIP'', 8, 10, N''OutOfService'', NULL)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CreatedAt', N'Location', N'Number', N'Seats', N'Status', N'UpdatedAt') AND [object_id] = OBJECT_ID(N'[DiningTables]'))
        SET IDENTITY_INSERT [DiningTables] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215215913_InitialCreate'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CostPerUnit', N'CreatedAt', N'Name', N'ReorderLevel', N'StockQuantity', N'SupplierId', N'Unit', N'UpdatedAt') AND [object_id] = OBJECT_ID(N'[Ingredients]'))
        SET IDENTITY_INSERT [Ingredients] ON;
    EXEC(N'INSERT INTO [Ingredients] ([Id], [CostPerUnit], [CreatedAt], [Name], [ReorderLevel], [StockQuantity], [SupplierId], [Unit], [UpdatedAt])
    VALUES (10, 60.0, ''2026-12-01T08:00:00.0000000Z'', N''Coffee Beans'', 2.0, 5.0, NULL, N''kg'', NULL),
    (12, 0.5, ''2026-12-01T08:00:00.0000000Z'', N''Taboon Bread'', 30.0, 100.0, NULL, N''piece'', NULL)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CostPerUnit', N'CreatedAt', N'Name', N'ReorderLevel', N'StockQuantity', N'SupplierId', N'Unit', N'UpdatedAt') AND [object_id] = OBJECT_ID(N'[Ingredients]'))
        SET IDENTITY_INSERT [Ingredients] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215215913_InitialCreate'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CreatedAt', N'Description', N'IsSystem', N'Name', N'UpdatedAt') AND [object_id] = OBJECT_ID(N'[Roles]'))
        SET IDENTITY_INSERT [Roles] ON;
    EXEC(N'INSERT INTO [Roles] ([Id], [CreatedAt], [Description], [IsSystem], [Name], [UpdatedAt])
    VALUES (1, ''2026-12-01T08:00:00.0000000Z'', N''Full access to the system'', CAST(1 AS bit), N''Admin'', NULL),
    (2, ''2026-12-01T08:00:00.0000000Z'', N''Runs the restaurant: menu, staff, stock, reports'', CAST(1 AS bit), N''Manager'', NULL),
    (3, ''2026-12-01T08:00:00.0000000Z'', N''Takes orders and payments'', CAST(1 AS bit), N''Cashier'', NULL),
    (4, ''2026-12-01T08:00:00.0000000Z'', N''Kitchen: order status and ingredients'', CAST(1 AS bit), N''Chef'', NULL),
    (5, ''2026-12-01T08:00:00.0000000Z'', N''Tables, reservations and orders'', CAST(1 AS bit), N''Waiter'', NULL),
    (6, ''2026-12-01T08:00:00.0000000Z'', N''Online customer: menu and own reservations'', CAST(1 AS bit), N''Customer'', NULL)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CreatedAt', N'Description', N'IsSystem', N'Name', N'UpdatedAt') AND [object_id] = OBJECT_ID(N'[Roles]'))
        SET IDENTITY_INSERT [Roles] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215215913_InitialCreate'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Address', N'ContactName', N'CreatedAt', N'Email', N'Name', N'Phone', N'UpdatedAt') AND [object_id] = OBJECT_ID(N'[Suppliers]'))
        SET IDENTITY_INSERT [Suppliers] ON;
    EXEC(N'INSERT INTO [Suppliers] ([Id], [Address], [ContactName], [CreatedAt], [Email], [Name], [Phone], [UpdatedAt])
    VALUES (1, N''Ramallah'', N''Mahmoud Issa'', ''2026-12-01T08:00:00.0000000Z'', N''orders@alquds-produce.example'', N''Al-Quds Fresh Produce'', N''022401001'', NULL),
    (2, N''Al-Bireh'', N''Basel Hijazi'', ''2026-12-01T08:00:00.0000000Z'', N''sales@rmeats.example'', N''Ramallah Meats Co.'', N''022401002'', NULL),
    (3, N''Nablus'', N''Huda Shaka'', ''2026-12-01T08:00:00.0000000Z'', NULL, N''Nablus Sweets & Dairy'', N''092381003'', NULL)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Address', N'ContactName', N'CreatedAt', N'Email', N'Name', N'Phone', N'UpdatedAt') AND [object_id] = OBJECT_ID(N'[Suppliers]'))
        SET IDENTITY_INSERT [Suppliers] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215215913_InitialCreate'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CostPerUnit', N'CreatedAt', N'Name', N'ReorderLevel', N'StockQuantity', N'SupplierId', N'Unit', N'UpdatedAt') AND [object_id] = OBJECT_ID(N'[Ingredients]'))
        SET IDENTITY_INSERT [Ingredients] ON;
    EXEC(N'INSERT INTO [Ingredients] ([Id], [CostPerUnit], [CreatedAt], [Name], [ReorderLevel], [StockQuantity], [SupplierId], [Unit], [UpdatedAt])
    VALUES (1, 6.5, ''2026-12-01T08:00:00.0000000Z'', N''Chickpeas'', 5.0, 25.0, 1, N''kg'', NULL),
    (2, 18.0, ''2026-12-01T08:00:00.0000000Z'', N''Tahini'', 3.0, 8.0, 1, N''kg'', NULL),
    (3, 22.0, ''2026-12-01T08:00:00.0000000Z'', N''Chicken'', 10.0, 30.0, 2, N''kg'', NULL),
    (4, 55.0, ''2026-12-01T08:00:00.0000000Z'', N''Lamb'', 5.0, 12.0, 2, N''kg'', NULL),
    (5, 7.0, ''2026-12-01T08:00:00.0000000Z'', N''Rice'', 10.0, 40.0, 1, N''kg'', NULL),
    (6, 4.0, ''2026-12-01T08:00:00.0000000Z'', N''Onions'', 5.0, 3.0, 1, N''kg'', NULL),
    (7, 35.0, ''2026-12-01T08:00:00.0000000Z'', N''Olive Oil'', 5.0, 15.0, 1, N''l'', NULL),
    (8, 40.0, ''2026-12-01T08:00:00.0000000Z'', N''Akkawi Cheese'', 4.0, 2.0, 3, N''kg'', NULL),
    (9, 6.0, ''2026-12-01T08:00:00.0000000Z'', N''Lemons'', 3.0, 10.0, 1, N''kg'', NULL),
    (11, 2.0, ''2026-12-01T08:00:00.0000000Z'', N''Fresh Mint'', 5.0, 20.0, 1, N''bunch'', NULL)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CostPerUnit', N'CreatedAt', N'Name', N'ReorderLevel', N'StockQuantity', N'SupplierId', N'Unit', N'UpdatedAt') AND [object_id] = OBJECT_ID(N'[Ingredients]'))
        SET IDENTITY_INSERT [Ingredients] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215215913_InitialCreate'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CategoryId', N'CreatedAt', N'Description', N'IsAvailable', N'Name', N'PreparationMinutes', N'Price', N'UpdatedAt') AND [object_id] = OBJECT_ID(N'[MenuItems]'))
        SET IDENTITY_INSERT [MenuItems] ON;
    EXEC(N'INSERT INTO [MenuItems] ([Id], [CategoryId], [CreatedAt], [Description], [IsAvailable], [Name], [PreparationMinutes], [Price], [UpdatedAt])
    VALUES (1, 1, ''2026-12-01T08:00:00.0000000Z'', N''Chickpeas, tahini and olive oil'', CAST(1 AS bit), N''Hummus'', 5, 12.0, NULL),
    (2, 1, ''2026-12-01T08:00:00.0000000Z'', N''Fresh vegetables, lemon and crispy bread'', CAST(1 AS bit), N''Fattoush Salad'', 8, 15.0, NULL),
    (3, 2, ''2026-12-01T08:00:00.0000000Z'', N''Roast chicken on taboon bread with onions and sumac'', CAST(1 AS bit), N''Chicken Musakhan'', 25, 45.0, NULL),
    (4, 2, ''2026-12-01T08:00:00.0000000Z'', N''Upside down rice with chicken and vegetables'', CAST(1 AS bit), N''Maqluba'', 30, 40.0, NULL),
    (5, 3, ''2026-12-01T08:00:00.0000000Z'', N''Lamb kebab, shish tawook and grilled vegetables'', CAST(1 AS bit), N''Mixed Grill Plate'', 25, 65.0, NULL),
    (6, 3, ''2026-12-01T08:00:00.0000000Z'', N''Marinated chicken skewers'', CAST(1 AS bit), N''Shish Tawook'', 20, 38.0, NULL),
    (7, 4, ''2026-12-01T08:00:00.0000000Z'', N''Hot cheese pastry with syrup'', CAST(1 AS bit), N''Knafeh'', 10, 18.0, NULL),
    (8, 5, ''2026-12-01T08:00:00.0000000Z'', N''Fresh lemon with mint'', CAST(1 AS bit), N''Lemon Mint'', 3, 10.0, NULL),
    (9, 5, ''2026-12-01T08:00:00.0000000Z'', N''Cardamom coffee'', CAST(1 AS bit), N''Turkish Coffee'', 4, 8.0, NULL),
    (10, 5, ''2026-12-01T08:00:00.0000000Z'', N''Fresh squeezed (seasonal)'', CAST(0 AS bit), N''Orange Juice'', 3, 12.0, NULL)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CategoryId', N'CreatedAt', N'Description', N'IsAvailable', N'Name', N'PreparationMinutes', N'Price', N'UpdatedAt') AND [object_id] = OBJECT_ID(N'[MenuItems]'))
        SET IDENTITY_INSERT [MenuItems] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215215913_InitialCreate'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CreatedAt', N'CustomerId', N'DiningTableId', N'Notes', N'PartySize', N'ReservedFor', N'Status', N'UpdatedAt') AND [object_id] = OBJECT_ID(N'[Reservations]'))
        SET IDENTITY_INSERT [Reservations] ON;
    EXEC(N'INSERT INTO [Reservations] ([Id], [CreatedAt], [CustomerId], [DiningTableId], [Notes], [PartySize], [ReservedFor], [Status], [UpdatedAt])
    VALUES (2, ''2026-12-01T08:00:00.0000000Z'', 2, 3, NULL, 4, ''2026-12-18T18:00:00.0000000Z'', N''Pending'', NULL),
    (3, ''2026-12-01T08:00:00.0000000Z'', 3, 7, NULL, 8, ''2026-12-10T11:00:00.0000000Z'', N''Completed'', NULL)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CreatedAt', N'CustomerId', N'DiningTableId', N'Notes', N'PartySize', N'ReservedFor', N'Status', N'UpdatedAt') AND [object_id] = OBJECT_ID(N'[Reservations]'))
        SET IDENTITY_INSERT [Reservations] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215215913_InitialCreate'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CreatedAt', N'Email', N'FullName', N'IsActive', N'PasswordHash', N'RoleId', N'UpdatedAt') AND [object_id] = OBJECT_ID(N'[Users]'))
        SET IDENTITY_INSERT [Users] ON;
    EXEC(N'INSERT INTO [Users] ([Id], [CreatedAt], [Email], [FullName], [IsActive], [PasswordHash], [RoleId], [UpdatedAt])
    VALUES (1, ''2026-12-01T08:00:00.0000000Z'', N''admin@restaurant.local'', N''Ahmad Odeh'', CAST(1 AS bit), N''AQAAAAIAAYagAAAAEJNgUFY0Gva94ot7zpLIhHTsdNhF6JREhUVJfm+Jb9p5NjqDLInLwOwBJ2Lmuj1tPA=='', 1, NULL),
    (2, ''2026-12-01T08:00:00.0000000Z'', N''manager@restaurant.local'', N''Sara Khalil'', CAST(1 AS bit), N''AQAAAAIAAYagAAAAEAQwTNRdvKjHq2WrK2QxZzjvtpscGG89qZ74GswzxKAB/sIWFgJLBQJLAp1oe1h4VA=='', 2, NULL),
    (3, ''2026-12-01T08:00:00.0000000Z'', N''cashier@restaurant.local'', N''Nour Hamdan'', CAST(1 AS bit), N''AQAAAAIAAYagAAAAEKXpaJgQ7Vm0/ev2TyNjZfM9Sey5uSHBNYhiAG4tueRnCNttUTxazO/EnmoeoBRdgA=='', 3, NULL),
    (4, ''2026-12-01T08:00:00.0000000Z'', N''chef@restaurant.local'', N''Khaled Mansour'', CAST(1 AS bit), N''AQAAAAIAAYagAAAAEKulK9215MbEKuWv/J9kCP5h1s7kKasmVK1ylpyPpTe15lZuz56zwL0LbXGuRtsGNg=='', 4, NULL),
    (5, ''2026-12-01T08:00:00.0000000Z'', N''waiter@restaurant.local'', N''Tareq Yasin'', CAST(1 AS bit), N''AQAAAAIAAYagAAAAELKbTXZCiWqOAJkVZ0cm/vnQTLZvO/LySYA46LNElV7ZBh/3mGir+2B9Bdr0I5N9Bg=='', 5, NULL),
    (6, ''2026-12-01T08:00:00.0000000Z'', N''customer@restaurant.local'', N''Lina Haddad'', CAST(1 AS bit), N''AQAAAAIAAYagAAAAEHONY0JBihxLNRQJWzTPNrHbDUewIr2bkhvE9AEEmmDp7bxshkSl8v+h4r2f5YPqzw=='', 6, NULL)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CreatedAt', N'Email', N'FullName', N'IsActive', N'PasswordHash', N'RoleId', N'UpdatedAt') AND [object_id] = OBJECT_ID(N'[Users]'))
        SET IDENTITY_INSERT [Users] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215215913_InitialCreate'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CreatedAt', N'Email', N'FullName', N'LoyaltyPoints', N'Phone', N'UpdatedAt', N'UserId') AND [object_id] = OBJECT_ID(N'[Customers]'))
        SET IDENTITY_INSERT [Customers] ON;
    EXEC(N'INSERT INTO [Customers] ([Id], [CreatedAt], [Email], [FullName], [LoyaltyPoints], [Phone], [UpdatedAt], [UserId])
    VALUES (1, ''2026-12-01T08:00:00.0000000Z'', N''customer@restaurant.local'', N''Lina Haddad'', 93, N''0599000001'', NULL, 6)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CreatedAt', N'Email', N'FullName', N'LoyaltyPoints', N'Phone', N'UpdatedAt', N'UserId') AND [object_id] = OBJECT_ID(N'[Customers]'))
        SET IDENTITY_INSERT [Customers] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215215913_InitialCreate'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CreatedAt', N'HireDate', N'MonthlySalary', N'Phone', N'Position', N'UpdatedAt', N'UserId') AND [object_id] = OBJECT_ID(N'[Employees]'))
        SET IDENTITY_INSERT [Employees] ON;
    EXEC(N'INSERT INTO [Employees] ([Id], [CreatedAt], [HireDate], [MonthlySalary], [Phone], [Position], [UpdatedAt], [UserId])
    VALUES (1, ''2026-12-01T08:00:00.0000000Z'', ''2022-01-10T00:00:00.0000000'', 9000.0, N''0599100001'', N''General Manager'', NULL, 1),
    (2, ''2026-12-01T08:00:00.0000000Z'', ''2023-03-01T00:00:00.0000000'', 6500.0, N''0599100002'', N''Floor Manager'', NULL, 2),
    (3, ''2026-12-01T08:00:00.0000000Z'', ''2024-06-15T00:00:00.0000000'', 3800.0, N''0599100003'', N''Cashier'', NULL, 3),
    (4, ''2026-12-01T08:00:00.0000000Z'', ''2022-09-01T00:00:00.0000000'', 7000.0, N''0599100004'', N''Head Chef'', NULL, 4),
    (5, ''2026-12-01T08:00:00.0000000Z'', ''2025-02-01T00:00:00.0000000'', 3200.0, N''0599100005'', N''Waiter'', NULL, 5)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CreatedAt', N'HireDate', N'MonthlySalary', N'Phone', N'Position', N'UpdatedAt', N'UserId') AND [object_id] = OBJECT_ID(N'[Employees]'))
        SET IDENTITY_INSERT [Employees] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215215913_InitialCreate'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'IngredientId', N'MenuItemId', N'QuantityRequired') AND [object_id] = OBJECT_ID(N'[MenuItemIngredients]'))
        SET IDENTITY_INSERT [MenuItemIngredients] ON;
    EXEC(N'INSERT INTO [MenuItemIngredients] ([IngredientId], [MenuItemId], [QuantityRequired])
    VALUES (1, 1, 0.15),
    (2, 1, 0.05),
    (7, 1, 0.02),
    (7, 2, 0.02),
    (9, 2, 0.03),
    (11, 2, 0.2),
    (3, 3, 0.35),
    (6, 3, 0.2),
    (7, 3, 0.05),
    (12, 3, 1.0),
    (3, 4, 0.25),
    (5, 4, 0.2),
    (3, 5, 0.2),
    (4, 5, 0.25),
    (3, 6, 0.3),
    (8, 7, 0.12),
    (9, 8, 0.1),
    (11, 8, 0.3),
    (10, 9, 0.01)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'IngredientId', N'MenuItemId', N'QuantityRequired') AND [object_id] = OBJECT_ID(N'[MenuItemIngredients]'))
        SET IDENTITY_INSERT [MenuItemIngredients] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215215913_InitialCreate'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CreatedAt', N'CreatedByUserId', N'CustomerId', N'DiningTableId', N'Notes', N'OrderNumber', N'Status', N'Subtotal', N'Tax', N'Total', N'Type', N'UpdatedAt') AND [object_id] = OBJECT_ID(N'[Orders]'))
        SET IDENTITY_INSERT [Orders] ON;
    EXEC(N'INSERT INTO [Orders] ([Id], [CreatedAt], [CreatedByUserId], [CustomerId], [DiningTableId], [Notes], [OrderNumber], [Status], [Subtotal], [Tax], [Total], [Type], [UpdatedAt])
    VALUES (1, ''2026-12-01T17:30:00.0000000Z'', 5, 2, 3, NULL, N''ORD-20261201-0001'', N''Paid'', 150.0, 24.0, 174.0, N''DineIn'', NULL),
    (3, ''2026-12-03T18:05:00.0000000Z'', 5, NULL, 4, N''No onions on the tawook'', N''ORD-20261203-0001'', N''Preparing'', 104.0, 16.64, 120.64, N''DineIn'', NULL)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CreatedAt', N'CreatedByUserId', N'CustomerId', N'DiningTableId', N'Notes', N'OrderNumber', N'Status', N'Subtotal', N'Tax', N'Total', N'Type', N'UpdatedAt') AND [object_id] = OBJECT_ID(N'[Orders]'))
        SET IDENTITY_INSERT [Orders] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215215913_InitialCreate'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CreatedAt', N'MenuItemId', N'Notes', N'OrderId', N'Quantity', N'UnitPrice', N'UpdatedAt') AND [object_id] = OBJECT_ID(N'[OrderItems]'))
        SET IDENTITY_INSERT [OrderItems] ON;
    EXEC(N'INSERT INTO [OrderItems] ([Id], [CreatedAt], [MenuItemId], [Notes], [OrderId], [Quantity], [UnitPrice], [UpdatedAt])
    VALUES (1, ''2026-12-01T08:00:00.0000000Z'', 5, NULL, 1, 2, 65.0, NULL),
    (2, ''2026-12-01T08:00:00.0000000Z'', 8, NULL, 1, 2, 10.0, NULL),
    (5, ''2026-12-01T08:00:00.0000000Z'', 1, NULL, 3, 1, 12.0, NULL),
    (6, ''2026-12-01T08:00:00.0000000Z'', 6, N''No onions'', 3, 2, 38.0, NULL),
    (7, ''2026-12-01T08:00:00.0000000Z'', 9, NULL, 3, 2, 8.0, NULL)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CreatedAt', N'MenuItemId', N'Notes', N'OrderId', N'Quantity', N'UnitPrice', N'UpdatedAt') AND [object_id] = OBJECT_ID(N'[OrderItems]'))
        SET IDENTITY_INSERT [OrderItems] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215215913_InitialCreate'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CreatedAt', N'CreatedByUserId', N'CustomerId', N'DiningTableId', N'Notes', N'OrderNumber', N'Status', N'Subtotal', N'Tax', N'Total', N'Type', N'UpdatedAt') AND [object_id] = OBJECT_ID(N'[Orders]'))
        SET IDENTITY_INSERT [Orders] ON;
    EXEC(N'INSERT INTO [Orders] ([Id], [CreatedAt], [CreatedByUserId], [CustomerId], [DiningTableId], [Notes], [OrderNumber], [Status], [Subtotal], [Tax], [Total], [Type], [UpdatedAt])
    VALUES (2, ''2026-12-02T12:15:00.0000000Z'', 3, 1, NULL, NULL, N''ORD-20261202-0001'', N''Paid'', 81.0, 12.96, 93.96, N''Takeaway'', NULL)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CreatedAt', N'CreatedByUserId', N'CustomerId', N'DiningTableId', N'Notes', N'OrderNumber', N'Status', N'Subtotal', N'Tax', N'Total', N'Type', N'UpdatedAt') AND [object_id] = OBJECT_ID(N'[Orders]'))
        SET IDENTITY_INSERT [Orders] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215215913_InitialCreate'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Amount', N'CreatedAt', N'Method', N'OrderId', N'PaidAt', N'PointsAwarded', N'ReceivedByUserId', N'Reference', N'UpdatedAt') AND [object_id] = OBJECT_ID(N'[Payments]'))
        SET IDENTITY_INSERT [Payments] ON;
    EXEC(N'INSERT INTO [Payments] ([Id], [Amount], [CreatedAt], [Method], [OrderId], [PaidAt], [PointsAwarded], [ReceivedByUserId], [Reference], [UpdatedAt])
    VALUES (1, 174.0, ''2026-12-01T08:00:00.0000000Z'', N''Card'', 1, ''2026-12-01T18:40:00.0000000Z'', 174, 3, N''POS-88231'', NULL)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Amount', N'CreatedAt', N'Method', N'OrderId', N'PaidAt', N'PointsAwarded', N'ReceivedByUserId', N'Reference', N'UpdatedAt') AND [object_id] = OBJECT_ID(N'[Payments]'))
        SET IDENTITY_INSERT [Payments] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215215913_InitialCreate'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CreatedAt', N'CustomerId', N'DiningTableId', N'Notes', N'PartySize', N'ReservedFor', N'Status', N'UpdatedAt') AND [object_id] = OBJECT_ID(N'[Reservations]'))
        SET IDENTITY_INSERT [Reservations] ON;
    EXEC(N'INSERT INTO [Reservations] ([Id], [CreatedAt], [CustomerId], [DiningTableId], [Notes], [PartySize], [ReservedFor], [Status], [UpdatedAt])
    VALUES (1, ''2026-12-01T08:00:00.0000000Z'', 1, 6, N''Birthday, needs a cake plate'', 5, ''2026-12-20T17:00:00.0000000Z'', N''Confirmed'', NULL)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CreatedAt', N'CustomerId', N'DiningTableId', N'Notes', N'PartySize', N'ReservedFor', N'Status', N'UpdatedAt') AND [object_id] = OBJECT_ID(N'[Reservations]'))
        SET IDENTITY_INSERT [Reservations] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215215913_InitialCreate'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CreatedAt', N'MenuItemId', N'Notes', N'OrderId', N'Quantity', N'UnitPrice', N'UpdatedAt') AND [object_id] = OBJECT_ID(N'[OrderItems]'))
        SET IDENTITY_INSERT [OrderItems] ON;
    EXEC(N'INSERT INTO [OrderItems] ([Id], [CreatedAt], [MenuItemId], [Notes], [OrderId], [Quantity], [UnitPrice], [UpdatedAt])
    VALUES (3, ''2026-12-01T08:00:00.0000000Z'', 3, NULL, 2, 1, 45.0, NULL),
    (4, ''2026-12-01T08:00:00.0000000Z'', 7, NULL, 2, 2, 18.0, NULL)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CreatedAt', N'MenuItemId', N'Notes', N'OrderId', N'Quantity', N'UnitPrice', N'UpdatedAt') AND [object_id] = OBJECT_ID(N'[OrderItems]'))
        SET IDENTITY_INSERT [OrderItems] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215215913_InitialCreate'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Amount', N'CreatedAt', N'Method', N'OrderId', N'PaidAt', N'PointsAwarded', N'ReceivedByUserId', N'Reference', N'UpdatedAt') AND [object_id] = OBJECT_ID(N'[Payments]'))
        SET IDENTITY_INSERT [Payments] ON;
    EXEC(N'INSERT INTO [Payments] ([Id], [Amount], [CreatedAt], [Method], [OrderId], [PaidAt], [PointsAwarded], [ReceivedByUserId], [Reference], [UpdatedAt])
    VALUES (2, 93.96, ''2026-12-01T08:00:00.0000000Z'', N''Cash'', 2, ''2026-12-02T12:20:00.0000000Z'', 93, 3, NULL, NULL)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Amount', N'CreatedAt', N'Method', N'OrderId', N'PaidAt', N'PointsAwarded', N'ReceivedByUserId', N'Reference', N'UpdatedAt') AND [object_id] = OBJECT_ID(N'[Payments]'))
        SET IDENTITY_INSERT [Payments] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215215913_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Categories_Name] ON [Categories] ([Name]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215215913_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Customers_Phone] ON [Customers] ([Phone]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215215913_InitialCreate'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_Customers_UserId] ON [Customers] ([UserId]) WHERE [UserId] IS NOT NULL');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215215913_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_DiningTables_Number] ON [DiningTables] ([Number]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215215913_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Employees_UserId] ON [Employees] ([UserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215215913_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Ingredients_Name] ON [Ingredients] ([Name]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215215913_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Ingredients_SupplierId] ON [Ingredients] ([SupplierId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215215913_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_MenuItemIngredients_IngredientId] ON [MenuItemIngredients] ([IngredientId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215215913_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_MenuItems_CategoryId_Name] ON [MenuItems] ([CategoryId], [Name]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215215913_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_OrderItems_MenuItemId] ON [OrderItems] ([MenuItemId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215215913_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_OrderItems_OrderId] ON [OrderItems] ([OrderId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215215913_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Orders_CreatedAt] ON [Orders] ([CreatedAt]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215215913_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Orders_CreatedByUserId] ON [Orders] ([CreatedByUserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215215913_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Orders_CustomerId] ON [Orders] ([CustomerId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215215913_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Orders_DiningTableId] ON [Orders] ([DiningTableId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215215913_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Orders_OrderNumber] ON [Orders] ([OrderNumber]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215215913_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Payments_OrderId] ON [Payments] ([OrderId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215215913_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Payments_ReceivedByUserId] ON [Payments] ([ReceivedByUserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215215913_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_RefreshTokens_TokenHash] ON [RefreshTokens] ([TokenHash]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215215913_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_RefreshTokens_UserId] ON [RefreshTokens] ([UserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215215913_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Reservations_CustomerId] ON [Reservations] ([CustomerId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215215913_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Reservations_DiningTableId_ReservedFor] ON [Reservations] ([DiningTableId], [ReservedFor]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215215913_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Roles_Name] ON [Roles] ([Name]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215215913_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Suppliers_Name] ON [Suppliers] ([Name]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215215913_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Users_Email] ON [Users] ([Email]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215215913_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Users_RoleId] ON [Users] ([RoleId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261215215913_InitialCreate'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261215215913_InitialCreate', N'8.0.11');
END;
GO

COMMIT;
GO

