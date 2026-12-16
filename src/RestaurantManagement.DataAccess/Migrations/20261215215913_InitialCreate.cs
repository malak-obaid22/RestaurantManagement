using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace RestaurantManagement.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateSequence(
                name: "OrderNumbers",
                startValue: 4L);

            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DiningTables",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Number = table.Column<int>(type: "int", nullable: false),
                    Seats = table.Column<int>(type: "int", nullable: false),
                    Location = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DiningTables", x => x.Id);
                    table.CheckConstraint("CK_DiningTables_Seats", "[Seats] > 0");
                });

            migrationBuilder.CreateTable(
                name: "Roles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    IsSystem = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Roles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Suppliers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ContactName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Phone = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    Address = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Suppliers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MenuItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Price = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    IsAvailable = table.Column<bool>(type: "bit", nullable: false),
                    PreparationMinutes = table.Column<int>(type: "int", nullable: false),
                    CategoryId = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MenuItems", x => x.Id);
                    table.CheckConstraint("CK_MenuItems_PreparationMinutes", "[PreparationMinutes] >= 0");
                    table.CheckConstraint("CK_MenuItems_Price", "[Price] > 0");
                    table.ForeignKey(
                        name: "FK_MenuItems_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    RoleId = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Users_Roles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "Roles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Ingredients",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    Unit = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    StockQuantity = table.Column<decimal>(type: "decimal(12,3)", precision: 12, scale: 3, nullable: false),
                    ReorderLevel = table.Column<decimal>(type: "decimal(12,3)", precision: 12, scale: 3, nullable: false),
                    CostPerUnit = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    SupplierId = table.Column<int>(type: "int", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Ingredients", x => x.Id);
                    table.CheckConstraint("CK_Ingredients_ReorderLevel", "[ReorderLevel] >= 0");
                    table.CheckConstraint("CK_Ingredients_Stock", "[StockQuantity] >= 0");
                    table.ForeignKey(
                        name: "FK_Ingredients_Suppliers_SupplierId",
                        column: x => x.SupplierId,
                        principalTable: "Suppliers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "Customers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    LoyaltyPoints = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Customers", x => x.Id);
                    table.CheckConstraint("CK_Customers_LoyaltyPoints", "[LoyaltyPoints] >= 0");
                    table.ForeignKey(
                        name: "FK_Customers_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "Employees",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Position = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    MonthlySalary = table.Column<decimal>(type: "decimal(12,2)", precision: 12, scale: 2, nullable: false),
                    HireDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Employees", x => x.Id);
                    table.CheckConstraint("CK_Employees_Salary", "[MonthlySalary] >= 0");
                    table.ForeignKey(
                        name: "FK_Employees_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RefreshTokens",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TokenHash = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    ExpiresAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RevokedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ReplacedById = table.Column<int>(type: "int", nullable: true),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RefreshTokens", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RefreshTokens_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MenuItemIngredients",
                columns: table => new
                {
                    MenuItemId = table.Column<int>(type: "int", nullable: false),
                    IngredientId = table.Column<int>(type: "int", nullable: false),
                    QuantityRequired = table.Column<decimal>(type: "decimal(10,3)", precision: 10, scale: 3, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MenuItemIngredients", x => new { x.MenuItemId, x.IngredientId });
                    table.CheckConstraint("CK_MenuItemIngredients_Quantity", "[QuantityRequired] > 0");
                    table.ForeignKey(
                        name: "FK_MenuItemIngredients_Ingredients_IngredientId",
                        column: x => x.IngredientId,
                        principalTable: "Ingredients",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MenuItemIngredients_MenuItems_MenuItemId",
                        column: x => x.MenuItemId,
                        principalTable: "MenuItems",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Orders",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrderNumber = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Type = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Subtotal = table.Column<decimal>(type: "decimal(12,2)", precision: 12, scale: 2, nullable: false),
                    Tax = table.Column<decimal>(type: "decimal(12,2)", precision: 12, scale: 2, nullable: false),
                    Total = table.Column<decimal>(type: "decimal(12,2)", precision: 12, scale: 2, nullable: false),
                    CustomerId = table.Column<int>(type: "int", nullable: true),
                    DiningTableId = table.Column<int>(type: "int", nullable: true),
                    CreatedByUserId = table.Column<int>(type: "int", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orders", x => x.Id);
                    table.CheckConstraint("CK_Orders_Total", "[Total] >= 0");
                    table.ForeignKey(
                        name: "FK_Orders_Customers_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Customers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Orders_DiningTables_DiningTableId",
                        column: x => x.DiningTableId,
                        principalTable: "DiningTables",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Orders_Users_CreatedByUserId",
                        column: x => x.CreatedByUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Reservations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ReservedFor = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PartySize = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CustomerId = table.Column<int>(type: "int", nullable: false),
                    DiningTableId = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reservations", x => x.Id);
                    table.CheckConstraint("CK_Reservations_PartySize", "[PartySize] > 0");
                    table.ForeignKey(
                        name: "FK_Reservations_Customers_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Customers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Reservations_DiningTables_DiningTableId",
                        column: x => x.DiningTableId,
                        principalTable: "DiningTables",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "OrderItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrderId = table.Column<int>(type: "int", nullable: false),
                    MenuItemId = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    UnitPrice = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderItems", x => x.Id);
                    table.CheckConstraint("CK_OrderItems_Quantity", "[Quantity] > 0");
                    table.ForeignKey(
                        name: "FK_OrderItems_MenuItems_MenuItemId",
                        column: x => x.MenuItemId,
                        principalTable: "MenuItems",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_OrderItems_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Payments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Amount = table.Column<decimal>(type: "decimal(12,2)", precision: 12, scale: 2, nullable: false),
                    Method = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    PaidAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Reference = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    PointsAwarded = table.Column<int>(type: "int", nullable: false),
                    OrderId = table.Column<int>(type: "int", nullable: false),
                    ReceivedByUserId = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Payments", x => x.Id);
                    table.CheckConstraint("CK_Payments_Amount", "[Amount] > 0");
                    table.CheckConstraint("CK_Payments_PointsAwarded", "[PointsAwarded] >= 0");
                    table.ForeignKey(
                        name: "FK_Payments_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Payments_Users_ReceivedByUserId",
                        column: x => x.ReceivedByUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "CreatedAt", "Description", "DisplayOrder", "Name", "UpdatedAt" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), "Cold and hot mezze", 1, "Starters", null },
                    { 2, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), "Traditional home style plates", 2, "Main Dishes", null },
                    { 3, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), "Charcoal grilled meat and chicken", 3, "Grills", null },
                    { 4, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), "Sweets", 4, "Desserts", null },
                    { 5, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), "Hot and cold drinks", 5, "Drinks", null }
                });

            migrationBuilder.InsertData(
                table: "Customers",
                columns: new[] { "Id", "CreatedAt", "Email", "FullName", "LoyaltyPoints", "Phone", "UpdatedAt", "UserId" },
                values: new object[,]
                {
                    { 2, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), "omar.saleh@example.com", "Omar Saleh", 174, "0599000002", null, null },
                    { 3, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), null, "Rana Khoury", 0, "0599000003", null, null },
                    { 4, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), "yousef.n@example.com", "Yousef Nasser", 20, "0599000004", null, null }
                });

            migrationBuilder.InsertData(
                table: "DiningTables",
                columns: new[] { "Id", "CreatedAt", "Location", "Number", "Seats", "Status", "UpdatedAt" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), "Indoor", 1, 2, "Available", null },
                    { 2, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), "Indoor", 2, 2, "Available", null },
                    { 3, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), "Indoor", 3, 4, "Available", null },
                    { 4, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), "Indoor", 4, 4, "Occupied", null },
                    { 5, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), "Terrace", 5, 4, "Available", null },
                    { 6, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), "Terrace", 6, 6, "Available", null },
                    { 7, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), "VIP", 7, 8, "Available", null },
                    { 8, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), "VIP", 8, 10, "OutOfService", null }
                });

            migrationBuilder.InsertData(
                table: "Ingredients",
                columns: new[] { "Id", "CostPerUnit", "CreatedAt", "Name", "ReorderLevel", "StockQuantity", "SupplierId", "Unit", "UpdatedAt" },
                values: new object[,]
                {
                    { 10, 60m, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), "Coffee Beans", 2m, 5m, null, "kg", null },
                    { 12, 0.5m, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), "Taboon Bread", 30m, 100m, null, "piece", null }
                });

            migrationBuilder.InsertData(
                table: "Roles",
                columns: new[] { "Id", "CreatedAt", "Description", "IsSystem", "Name", "UpdatedAt" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), "Full access to the system", true, "Admin", null },
                    { 2, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), "Runs the restaurant: menu, staff, stock, reports", true, "Manager", null },
                    { 3, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), "Takes orders and payments", true, "Cashier", null },
                    { 4, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), "Kitchen: order status and ingredients", true, "Chef", null },
                    { 5, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), "Tables, reservations and orders", true, "Waiter", null },
                    { 6, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), "Online customer: menu and own reservations", true, "Customer", null }
                });

            migrationBuilder.InsertData(
                table: "Suppliers",
                columns: new[] { "Id", "Address", "ContactName", "CreatedAt", "Email", "Name", "Phone", "UpdatedAt" },
                values: new object[,]
                {
                    { 1, "Ramallah", "Mahmoud Issa", new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), "orders@alquds-produce.example", "Al-Quds Fresh Produce", "022401001", null },
                    { 2, "Al-Bireh", "Basel Hijazi", new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), "sales@rmeats.example", "Ramallah Meats Co.", "022401002", null },
                    { 3, "Nablus", "Huda Shaka", new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), null, "Nablus Sweets & Dairy", "092381003", null }
                });

            migrationBuilder.InsertData(
                table: "Ingredients",
                columns: new[] { "Id", "CostPerUnit", "CreatedAt", "Name", "ReorderLevel", "StockQuantity", "SupplierId", "Unit", "UpdatedAt" },
                values: new object[,]
                {
                    { 1, 6.5m, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), "Chickpeas", 5m, 25m, 1, "kg", null },
                    { 2, 18m, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), "Tahini", 3m, 8m, 1, "kg", null },
                    { 3, 22m, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), "Chicken", 10m, 30m, 2, "kg", null },
                    { 4, 55m, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), "Lamb", 5m, 12m, 2, "kg", null },
                    { 5, 7m, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), "Rice", 10m, 40m, 1, "kg", null },
                    { 6, 4m, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), "Onions", 5m, 3m, 1, "kg", null },
                    { 7, 35m, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), "Olive Oil", 5m, 15m, 1, "l", null },
                    { 8, 40m, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), "Akkawi Cheese", 4m, 2m, 3, "kg", null },
                    { 9, 6m, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), "Lemons", 3m, 10m, 1, "kg", null },
                    { 11, 2m, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), "Fresh Mint", 5m, 20m, 1, "bunch", null }
                });

            migrationBuilder.InsertData(
                table: "MenuItems",
                columns: new[] { "Id", "CategoryId", "CreatedAt", "Description", "IsAvailable", "Name", "PreparationMinutes", "Price", "UpdatedAt" },
                values: new object[,]
                {
                    { 1, 1, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), "Chickpeas, tahini and olive oil", true, "Hummus", 5, 12m, null },
                    { 2, 1, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), "Fresh vegetables, lemon and crispy bread", true, "Fattoush Salad", 8, 15m, null },
                    { 3, 2, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), "Roast chicken on taboon bread with onions and sumac", true, "Chicken Musakhan", 25, 45m, null },
                    { 4, 2, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), "Upside down rice with chicken and vegetables", true, "Maqluba", 30, 40m, null },
                    { 5, 3, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), "Lamb kebab, shish tawook and grilled vegetables", true, "Mixed Grill Plate", 25, 65m, null },
                    { 6, 3, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), "Marinated chicken skewers", true, "Shish Tawook", 20, 38m, null },
                    { 7, 4, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), "Hot cheese pastry with syrup", true, "Knafeh", 10, 18m, null },
                    { 8, 5, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), "Fresh lemon with mint", true, "Lemon Mint", 3, 10m, null },
                    { 9, 5, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), "Cardamom coffee", true, "Turkish Coffee", 4, 8m, null },
                    { 10, 5, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), "Fresh squeezed (seasonal)", false, "Orange Juice", 3, 12m, null }
                });

            migrationBuilder.InsertData(
                table: "Reservations",
                columns: new[] { "Id", "CreatedAt", "CustomerId", "DiningTableId", "Notes", "PartySize", "ReservedFor", "Status", "UpdatedAt" },
                values: new object[,]
                {
                    { 2, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), 2, 3, null, 4, new DateTime(2026, 12, 18, 18, 0, 0, 0, DateTimeKind.Utc), "Pending", null },
                    { 3, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), 3, 7, null, 8, new DateTime(2026, 12, 10, 11, 0, 0, 0, DateTimeKind.Utc), "Completed", null }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "CreatedAt", "Email", "FullName", "IsActive", "PasswordHash", "RoleId", "UpdatedAt" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), "admin@restaurant.local", "Ahmad Odeh", true, "AQAAAAIAAYagAAAAEJNgUFY0Gva94ot7zpLIhHTsdNhF6JREhUVJfm+Jb9p5NjqDLInLwOwBJ2Lmuj1tPA==", 1, null },
                    { 2, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), "manager@restaurant.local", "Sara Khalil", true, "AQAAAAIAAYagAAAAEAQwTNRdvKjHq2WrK2QxZzjvtpscGG89qZ74GswzxKAB/sIWFgJLBQJLAp1oe1h4VA==", 2, null },
                    { 3, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), "cashier@restaurant.local", "Nour Hamdan", true, "AQAAAAIAAYagAAAAEKXpaJgQ7Vm0/ev2TyNjZfM9Sey5uSHBNYhiAG4tueRnCNttUTxazO/EnmoeoBRdgA==", 3, null },
                    { 4, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), "chef@restaurant.local", "Khaled Mansour", true, "AQAAAAIAAYagAAAAEKulK9215MbEKuWv/J9kCP5h1s7kKasmVK1ylpyPpTe15lZuz56zwL0LbXGuRtsGNg==", 4, null },
                    { 5, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), "waiter@restaurant.local", "Tareq Yasin", true, "AQAAAAIAAYagAAAAELKbTXZCiWqOAJkVZ0cm/vnQTLZvO/LySYA46LNElV7ZBh/3mGir+2B9Bdr0I5N9Bg==", 5, null },
                    { 6, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), "customer@restaurant.local", "Lina Haddad", true, "AQAAAAIAAYagAAAAEHONY0JBihxLNRQJWzTPNrHbDUewIr2bkhvE9AEEmmDp7bxshkSl8v+h4r2f5YPqzw==", 6, null }
                });

            migrationBuilder.InsertData(
                table: "Customers",
                columns: new[] { "Id", "CreatedAt", "Email", "FullName", "LoyaltyPoints", "Phone", "UpdatedAt", "UserId" },
                values: new object[] { 1, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), "customer@restaurant.local", "Lina Haddad", 93, "0599000001", null, 6 });

            migrationBuilder.InsertData(
                table: "Employees",
                columns: new[] { "Id", "CreatedAt", "HireDate", "MonthlySalary", "Phone", "Position", "UpdatedAt", "UserId" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), new DateTime(2022, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 9000m, "0599100001", "General Manager", null, 1 },
                    { 2, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), new DateTime(2023, 3, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 6500m, "0599100002", "Floor Manager", null, 2 },
                    { 3, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), new DateTime(2024, 6, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 3800m, "0599100003", "Cashier", null, 3 },
                    { 4, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), new DateTime(2022, 9, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 7000m, "0599100004", "Head Chef", null, 4 },
                    { 5, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), new DateTime(2025, 2, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 3200m, "0599100005", "Waiter", null, 5 }
                });

            migrationBuilder.InsertData(
                table: "MenuItemIngredients",
                columns: new[] { "IngredientId", "MenuItemId", "QuantityRequired" },
                values: new object[,]
                {
                    { 1, 1, 0.150m },
                    { 2, 1, 0.050m },
                    { 7, 1, 0.020m },
                    { 7, 2, 0.020m },
                    { 9, 2, 0.030m },
                    { 11, 2, 0.200m },
                    { 3, 3, 0.350m },
                    { 6, 3, 0.200m },
                    { 7, 3, 0.050m },
                    { 12, 3, 1m },
                    { 3, 4, 0.250m },
                    { 5, 4, 0.200m },
                    { 3, 5, 0.200m },
                    { 4, 5, 0.250m },
                    { 3, 6, 0.300m },
                    { 8, 7, 0.120m },
                    { 9, 8, 0.100m },
                    { 11, 8, 0.300m },
                    { 10, 9, 0.010m }
                });

            migrationBuilder.InsertData(
                table: "Orders",
                columns: new[] { "Id", "CreatedAt", "CreatedByUserId", "CustomerId", "DiningTableId", "Notes", "OrderNumber", "Status", "Subtotal", "Tax", "Total", "Type", "UpdatedAt" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 12, 1, 17, 30, 0, 0, DateTimeKind.Utc), 5, 2, 3, null, "ORD-20261201-0001", "Paid", 150.00m, 24.00m, 174.00m, "DineIn", null },
                    { 3, new DateTime(2026, 12, 3, 18, 5, 0, 0, DateTimeKind.Utc), 5, null, 4, "No onions on the tawook", "ORD-20261203-0001", "Preparing", 104.00m, 16.64m, 120.64m, "DineIn", null }
                });

            migrationBuilder.InsertData(
                table: "OrderItems",
                columns: new[] { "Id", "CreatedAt", "MenuItemId", "Notes", "OrderId", "Quantity", "UnitPrice", "UpdatedAt" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), 5, null, 1, 2, 65m, null },
                    { 2, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), 8, null, 1, 2, 10m, null },
                    { 5, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), 1, null, 3, 1, 12m, null },
                    { 6, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), 6, "No onions", 3, 2, 38m, null },
                    { 7, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), 9, null, 3, 2, 8m, null }
                });

            migrationBuilder.InsertData(
                table: "Orders",
                columns: new[] { "Id", "CreatedAt", "CreatedByUserId", "CustomerId", "DiningTableId", "Notes", "OrderNumber", "Status", "Subtotal", "Tax", "Total", "Type", "UpdatedAt" },
                values: new object[] { 2, new DateTime(2026, 12, 2, 12, 15, 0, 0, DateTimeKind.Utc), 3, 1, null, null, "ORD-20261202-0001", "Paid", 81.00m, 12.96m, 93.96m, "Takeaway", null });

            migrationBuilder.InsertData(
                table: "Payments",
                columns: new[] { "Id", "Amount", "CreatedAt", "Method", "OrderId", "PaidAt", "PointsAwarded", "ReceivedByUserId", "Reference", "UpdatedAt" },
                values: new object[] { 1, 174.00m, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), "Card", 1, new DateTime(2026, 12, 1, 18, 40, 0, 0, DateTimeKind.Utc), 174, 3, "POS-88231", null });

            migrationBuilder.InsertData(
                table: "Reservations",
                columns: new[] { "Id", "CreatedAt", "CustomerId", "DiningTableId", "Notes", "PartySize", "ReservedFor", "Status", "UpdatedAt" },
                values: new object[] { 1, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), 1, 6, "Birthday, needs a cake plate", 5, new DateTime(2026, 12, 20, 17, 0, 0, 0, DateTimeKind.Utc), "Confirmed", null });

            migrationBuilder.InsertData(
                table: "OrderItems",
                columns: new[] { "Id", "CreatedAt", "MenuItemId", "Notes", "OrderId", "Quantity", "UnitPrice", "UpdatedAt" },
                values: new object[,]
                {
                    { 3, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), 3, null, 2, 1, 45m, null },
                    { 4, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), 7, null, 2, 2, 18m, null }
                });

            migrationBuilder.InsertData(
                table: "Payments",
                columns: new[] { "Id", "Amount", "CreatedAt", "Method", "OrderId", "PaidAt", "PointsAwarded", "ReceivedByUserId", "Reference", "UpdatedAt" },
                values: new object[] { 2, 93.96m, new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Utc), "Cash", 2, new DateTime(2026, 12, 2, 12, 20, 0, 0, DateTimeKind.Utc), 93, 3, null, null });

            migrationBuilder.CreateIndex(
                name: "IX_Categories_Name",
                table: "Categories",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Customers_Phone",
                table: "Customers",
                column: "Phone",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Customers_UserId",
                table: "Customers",
                column: "UserId",
                unique: true,
                filter: "[UserId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_DiningTables_Number",
                table: "DiningTables",
                column: "Number",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Employees_UserId",
                table: "Employees",
                column: "UserId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Ingredients_Name",
                table: "Ingredients",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Ingredients_SupplierId",
                table: "Ingredients",
                column: "SupplierId");

            migrationBuilder.CreateIndex(
                name: "IX_MenuItemIngredients_IngredientId",
                table: "MenuItemIngredients",
                column: "IngredientId");

            migrationBuilder.CreateIndex(
                name: "IX_MenuItems_CategoryId_Name",
                table: "MenuItems",
                columns: new[] { "CategoryId", "Name" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OrderItems_MenuItemId",
                table: "OrderItems",
                column: "MenuItemId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderItems_OrderId",
                table: "OrderItems",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_CreatedAt",
                table: "Orders",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_CreatedByUserId",
                table: "Orders",
                column: "CreatedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_CustomerId",
                table: "Orders",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_DiningTableId",
                table: "Orders",
                column: "DiningTableId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_OrderNumber",
                table: "Orders",
                column: "OrderNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Payments_OrderId",
                table: "Payments",
                column: "OrderId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Payments_ReceivedByUserId",
                table: "Payments",
                column: "ReceivedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_RefreshTokens_TokenHash",
                table: "RefreshTokens",
                column: "TokenHash",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RefreshTokens_UserId",
                table: "RefreshTokens",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Reservations_CustomerId",
                table: "Reservations",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_Reservations_DiningTableId_ReservedFor",
                table: "Reservations",
                columns: new[] { "DiningTableId", "ReservedFor" });

            migrationBuilder.CreateIndex(
                name: "IX_Roles_Name",
                table: "Roles",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Suppliers_Name",
                table: "Suppliers",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_Email",
                table: "Users",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_RoleId",
                table: "Users",
                column: "RoleId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Employees");

            migrationBuilder.DropTable(
                name: "MenuItemIngredients");

            migrationBuilder.DropTable(
                name: "OrderItems");

            migrationBuilder.DropTable(
                name: "Payments");

            migrationBuilder.DropTable(
                name: "RefreshTokens");

            migrationBuilder.DropTable(
                name: "Reservations");

            migrationBuilder.DropTable(
                name: "Ingredients");

            migrationBuilder.DropTable(
                name: "MenuItems");

            migrationBuilder.DropTable(
                name: "Orders");

            migrationBuilder.DropTable(
                name: "Suppliers");

            migrationBuilder.DropTable(
                name: "Categories");

            migrationBuilder.DropTable(
                name: "Customers");

            migrationBuilder.DropTable(
                name: "DiningTables");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Roles");

            migrationBuilder.DropSequence(
                name: "OrderNumbers");
        }
    }
}
