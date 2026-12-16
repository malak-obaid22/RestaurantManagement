using Microsoft.EntityFrameworkCore;
using RestaurantManagement.Core.Entities;
using RestaurantManagement.Core.Enums;

namespace RestaurantManagement.DataAccess.Seed;

/// <summary>
/// Starting data written into the InitialCreate migration with HasData.
/// Dates are fixed (HasData needs constant values).
/// Seed logins (change them before any real use):
///   admin@restaurant.local / Admin@1234      manager@restaurant.local / Manager@1234
///   cashier@restaurant.local / Cashier@1234  chef@restaurant.local / Chef@1234
///   waiter@restaurant.local / Waiter@1234    customer@restaurant.local / Customer@1234
/// </summary>
public static class SeedData
{
    private static readonly DateTime Seeded = new(2026, 12, 1, 8, 0, 0, DateTimeKind.Utc);

    public static void Seed(this ModelBuilder mb)
    {
        mb.Entity<Role>().HasData(
            new Role { Id = 1, Name = "Admin", Description = "Full access to the system", IsSystem = true, CreatedAt = Seeded },
            new Role { Id = 2, Name = "Manager", Description = "Runs the restaurant: menu, staff, stock, reports", IsSystem = true, CreatedAt = Seeded },
            new Role { Id = 3, Name = "Cashier", Description = "Takes orders and payments", IsSystem = true, CreatedAt = Seeded },
            new Role { Id = 4, Name = "Chef", Description = "Kitchen: order status and ingredients", IsSystem = true, CreatedAt = Seeded },
            new Role { Id = 5, Name = "Waiter", Description = "Tables, reservations and orders", IsSystem = true, CreatedAt = Seeded },
            new Role { Id = 6, Name = "Customer", Description = "Online customer: menu and own reservations", IsSystem = true, CreatedAt = Seeded });

        // Password hashes made with ASP.NET Core PasswordHasher (PBKDF2, salted).
        mb.Entity<User>().HasData(
            new User { Id = 1, FullName = "Ahmad Odeh", Email = "admin@restaurant.local", RoleId = 1, IsActive = true, CreatedAt = Seeded,
                PasswordHash = "AQAAAAIAAYagAAAAEJNgUFY0Gva94ot7zpLIhHTsdNhF6JREhUVJfm+Jb9p5NjqDLInLwOwBJ2Lmuj1tPA==" },
            new User { Id = 2, FullName = "Sara Khalil", Email = "manager@restaurant.local", RoleId = 2, IsActive = true, CreatedAt = Seeded,
                PasswordHash = "AQAAAAIAAYagAAAAEAQwTNRdvKjHq2WrK2QxZzjvtpscGG89qZ74GswzxKAB/sIWFgJLBQJLAp1oe1h4VA==" },
            new User { Id = 3, FullName = "Nour Hamdan", Email = "cashier@restaurant.local", RoleId = 3, IsActive = true, CreatedAt = Seeded,
                PasswordHash = "AQAAAAIAAYagAAAAEKXpaJgQ7Vm0/ev2TyNjZfM9Sey5uSHBNYhiAG4tueRnCNttUTxazO/EnmoeoBRdgA==" },
            new User { Id = 4, FullName = "Khaled Mansour", Email = "chef@restaurant.local", RoleId = 4, IsActive = true, CreatedAt = Seeded,
                PasswordHash = "AQAAAAIAAYagAAAAEKulK9215MbEKuWv/J9kCP5h1s7kKasmVK1ylpyPpTe15lZuz56zwL0LbXGuRtsGNg==" },
            new User { Id = 5, FullName = "Tareq Yasin", Email = "waiter@restaurant.local", RoleId = 5, IsActive = true, CreatedAt = Seeded,
                PasswordHash = "AQAAAAIAAYagAAAAELKbTXZCiWqOAJkVZ0cm/vnQTLZvO/LySYA46LNElV7ZBh/3mGir+2B9Bdr0I5N9Bg==" },
            new User { Id = 6, FullName = "Lina Haddad", Email = "customer@restaurant.local", RoleId = 6, IsActive = true, CreatedAt = Seeded,
                PasswordHash = "AQAAAAIAAYagAAAAEHONY0JBihxLNRQJWzTPNrHbDUewIr2bkhvE9AEEmmDp7bxshkSl8v+h4r2f5YPqzw==" });

        mb.Entity<Employee>().HasData(
            new Employee { Id = 1, UserId = 1, Position = "General Manager", Phone = "0599100001", MonthlySalary = 9000, HireDate = new DateTime(2022, 1, 10), CreatedAt = Seeded },
            new Employee { Id = 2, UserId = 2, Position = "Floor Manager", Phone = "0599100002", MonthlySalary = 6500, HireDate = new DateTime(2023, 3, 1), CreatedAt = Seeded },
            new Employee { Id = 3, UserId = 3, Position = "Cashier", Phone = "0599100003", MonthlySalary = 3800, HireDate = new DateTime(2024, 6, 15), CreatedAt = Seeded },
            new Employee { Id = 4, UserId = 4, Position = "Head Chef", Phone = "0599100004", MonthlySalary = 7000, HireDate = new DateTime(2022, 9, 1), CreatedAt = Seeded },
            new Employee { Id = 5, UserId = 5, Position = "Waiter", Phone = "0599100005", MonthlySalary = 3200, HireDate = new DateTime(2025, 2, 1), CreatedAt = Seeded });

        mb.Entity<Customer>().HasData(
            new Customer { Id = 1, FullName = "Lina Haddad", Phone = "0599000001", Email = "customer@restaurant.local", LoyaltyPoints = 93, UserId = 6, CreatedAt = Seeded },
            new Customer { Id = 2, FullName = "Omar Saleh", Phone = "0599000002", Email = "omar.saleh@example.com", LoyaltyPoints = 174, CreatedAt = Seeded },
            new Customer { Id = 3, FullName = "Rana Khoury", Phone = "0599000003", LoyaltyPoints = 0, CreatedAt = Seeded },
            new Customer { Id = 4, FullName = "Yousef Nasser", Phone = "0599000004", Email = "yousef.n@example.com", LoyaltyPoints = 20, CreatedAt = Seeded });

        mb.Entity<Category>().HasData(
            new Category { Id = 1, Name = "Starters", Description = "Cold and hot mezze", DisplayOrder = 1, CreatedAt = Seeded },
            new Category { Id = 2, Name = "Main Dishes", Description = "Traditional home style plates", DisplayOrder = 2, CreatedAt = Seeded },
            new Category { Id = 3, Name = "Grills", Description = "Charcoal grilled meat and chicken", DisplayOrder = 3, CreatedAt = Seeded },
            new Category { Id = 4, Name = "Desserts", Description = "Sweets", DisplayOrder = 4, CreatedAt = Seeded },
            new Category { Id = 5, Name = "Drinks", Description = "Hot and cold drinks", DisplayOrder = 5, CreatedAt = Seeded });

        mb.Entity<Supplier>().HasData(
            new Supplier { Id = 1, Name = "Al-Quds Fresh Produce", ContactName = "Mahmoud Issa", Phone = "022401001", Email = "orders@alquds-produce.example", Address = "Ramallah", CreatedAt = Seeded },
            new Supplier { Id = 2, Name = "Ramallah Meats Co.", ContactName = "Basel Hijazi", Phone = "022401002", Email = "sales@rmeats.example", Address = "Al-Bireh", CreatedAt = Seeded },
            new Supplier { Id = 3, Name = "Nablus Sweets & Dairy", ContactName = "Huda Shaka", Phone = "092381003", Address = "Nablus", CreatedAt = Seeded });

        mb.Entity<Ingredient>().HasData(
            new Ingredient { Id = 1, Name = "Chickpeas", Unit = "kg", StockQuantity = 25, ReorderLevel = 5, CostPerUnit = 6.5m, SupplierId = 1, CreatedAt = Seeded },
            new Ingredient { Id = 2, Name = "Tahini", Unit = "kg", StockQuantity = 8, ReorderLevel = 3, CostPerUnit = 18, SupplierId = 1, CreatedAt = Seeded },
            new Ingredient { Id = 3, Name = "Chicken", Unit = "kg", StockQuantity = 30, ReorderLevel = 10, CostPerUnit = 22, SupplierId = 2, CreatedAt = Seeded },
            new Ingredient { Id = 4, Name = "Lamb", Unit = "kg", StockQuantity = 12, ReorderLevel = 5, CostPerUnit = 55, SupplierId = 2, CreatedAt = Seeded },
            new Ingredient { Id = 5, Name = "Rice", Unit = "kg", StockQuantity = 40, ReorderLevel = 10, CostPerUnit = 7, SupplierId = 1, CreatedAt = Seeded },
            new Ingredient { Id = 6, Name = "Onions", Unit = "kg", StockQuantity = 3, ReorderLevel = 5, CostPerUnit = 4, SupplierId = 1, CreatedAt = Seeded },
            new Ingredient { Id = 7, Name = "Olive Oil", Unit = "l", StockQuantity = 15, ReorderLevel = 5, CostPerUnit = 35, SupplierId = 1, CreatedAt = Seeded },
            new Ingredient { Id = 8, Name = "Akkawi Cheese", Unit = "kg", StockQuantity = 2, ReorderLevel = 4, CostPerUnit = 40, SupplierId = 3, CreatedAt = Seeded },
            new Ingredient { Id = 9, Name = "Lemons", Unit = "kg", StockQuantity = 10, ReorderLevel = 3, CostPerUnit = 6, SupplierId = 1, CreatedAt = Seeded },
            new Ingredient { Id = 10, Name = "Coffee Beans", Unit = "kg", StockQuantity = 5, ReorderLevel = 2, CostPerUnit = 60, CreatedAt = Seeded },
            new Ingredient { Id = 11, Name = "Fresh Mint", Unit = "bunch", StockQuantity = 20, ReorderLevel = 5, CostPerUnit = 2, SupplierId = 1, CreatedAt = Seeded },
            new Ingredient { Id = 12, Name = "Taboon Bread", Unit = "piece", StockQuantity = 100, ReorderLevel = 30, CostPerUnit = 0.5m, CreatedAt = Seeded });

        mb.Entity<MenuItem>().HasData(
            new MenuItem { Id = 1, Name = "Hummus", Description = "Chickpeas, tahini and olive oil", Price = 12, PreparationMinutes = 5, CategoryId = 1, CreatedAt = Seeded },
            new MenuItem { Id = 2, Name = "Fattoush Salad", Description = "Fresh vegetables, lemon and crispy bread", Price = 15, PreparationMinutes = 8, CategoryId = 1, CreatedAt = Seeded },
            new MenuItem { Id = 3, Name = "Chicken Musakhan", Description = "Roast chicken on taboon bread with onions and sumac", Price = 45, PreparationMinutes = 25, CategoryId = 2, CreatedAt = Seeded },
            new MenuItem { Id = 4, Name = "Maqluba", Description = "Upside down rice with chicken and vegetables", Price = 40, PreparationMinutes = 30, CategoryId = 2, CreatedAt = Seeded },
            new MenuItem { Id = 5, Name = "Mixed Grill Plate", Description = "Lamb kebab, shish tawook and grilled vegetables", Price = 65, PreparationMinutes = 25, CategoryId = 3, CreatedAt = Seeded },
            new MenuItem { Id = 6, Name = "Shish Tawook", Description = "Marinated chicken skewers", Price = 38, PreparationMinutes = 20, CategoryId = 3, CreatedAt = Seeded },
            new MenuItem { Id = 7, Name = "Knafeh", Description = "Hot cheese pastry with syrup", Price = 18, PreparationMinutes = 10, CategoryId = 4, CreatedAt = Seeded },
            new MenuItem { Id = 8, Name = "Lemon Mint", Description = "Fresh lemon with mint", Price = 10, PreparationMinutes = 3, CategoryId = 5, CreatedAt = Seeded },
            new MenuItem { Id = 9, Name = "Turkish Coffee", Description = "Cardamom coffee", Price = 8, PreparationMinutes = 4, CategoryId = 5, CreatedAt = Seeded },
            new MenuItem { Id = 10, Name = "Orange Juice", Description = "Fresh squeezed (seasonal)", Price = 12, PreparationMinutes = 3, CategoryId = 5, IsAvailable = false, CreatedAt = Seeded });

        mb.Entity<MenuItemIngredient>().HasData(
            new MenuItemIngredient { MenuItemId = 1, IngredientId = 1, QuantityRequired = 0.150m },
            new MenuItemIngredient { MenuItemId = 1, IngredientId = 2, QuantityRequired = 0.050m },
            new MenuItemIngredient { MenuItemId = 1, IngredientId = 7, QuantityRequired = 0.020m },
            new MenuItemIngredient { MenuItemId = 2, IngredientId = 9, QuantityRequired = 0.030m },
            new MenuItemIngredient { MenuItemId = 2, IngredientId = 7, QuantityRequired = 0.020m },
            new MenuItemIngredient { MenuItemId = 2, IngredientId = 11, QuantityRequired = 0.200m },
            new MenuItemIngredient { MenuItemId = 3, IngredientId = 3, QuantityRequired = 0.350m },
            new MenuItemIngredient { MenuItemId = 3, IngredientId = 6, QuantityRequired = 0.200m },
            new MenuItemIngredient { MenuItemId = 3, IngredientId = 7, QuantityRequired = 0.050m },
            new MenuItemIngredient { MenuItemId = 3, IngredientId = 12, QuantityRequired = 1m },
            new MenuItemIngredient { MenuItemId = 4, IngredientId = 5, QuantityRequired = 0.200m },
            new MenuItemIngredient { MenuItemId = 4, IngredientId = 3, QuantityRequired = 0.250m },
            new MenuItemIngredient { MenuItemId = 5, IngredientId = 4, QuantityRequired = 0.250m },
            new MenuItemIngredient { MenuItemId = 5, IngredientId = 3, QuantityRequired = 0.200m },
            new MenuItemIngredient { MenuItemId = 6, IngredientId = 3, QuantityRequired = 0.300m },
            new MenuItemIngredient { MenuItemId = 7, IngredientId = 8, QuantityRequired = 0.120m },
            new MenuItemIngredient { MenuItemId = 8, IngredientId = 9, QuantityRequired = 0.100m },
            new MenuItemIngredient { MenuItemId = 8, IngredientId = 11, QuantityRequired = 0.300m },
            new MenuItemIngredient { MenuItemId = 9, IngredientId = 10, QuantityRequired = 0.010m });

        mb.Entity<DiningTable>().HasData(
            new DiningTable { Id = 1, Number = 1, Seats = 2, Location = "Indoor", CreatedAt = Seeded },
            new DiningTable { Id = 2, Number = 2, Seats = 2, Location = "Indoor", CreatedAt = Seeded },
            new DiningTable { Id = 3, Number = 3, Seats = 4, Location = "Indoor", CreatedAt = Seeded },
            new DiningTable { Id = 4, Number = 4, Seats = 4, Location = "Indoor", Status = TableStatus.Occupied, CreatedAt = Seeded },
            new DiningTable { Id = 5, Number = 5, Seats = 4, Location = "Terrace", CreatedAt = Seeded },
            new DiningTable { Id = 6, Number = 6, Seats = 6, Location = "Terrace", CreatedAt = Seeded },
            new DiningTable { Id = 7, Number = 7, Seats = 8, Location = "VIP", CreatedAt = Seeded },
            new DiningTable { Id = 8, Number = 8, Seats = 10, Location = "VIP", Status = TableStatus.OutOfService, CreatedAt = Seeded });

        mb.Entity<Reservation>().HasData(
            new Reservation { Id = 1, CustomerId = 1, DiningTableId = 6, ReservedFor = new DateTime(2026, 12, 20, 17, 0, 0, DateTimeKind.Utc), PartySize = 5, Status = ReservationStatus.Confirmed, Notes = "Birthday, needs a cake plate", CreatedAt = Seeded },
            new Reservation { Id = 2, CustomerId = 2, DiningTableId = 3, ReservedFor = new DateTime(2026, 12, 18, 18, 0, 0, DateTimeKind.Utc), PartySize = 4, Status = ReservationStatus.Pending, CreatedAt = Seeded },
            new Reservation { Id = 3, CustomerId = 3, DiningTableId = 7, ReservedFor = new DateTime(2026, 12, 10, 11, 0, 0, DateTimeKind.Utc), PartySize = 8, Status = ReservationStatus.Completed, CreatedAt = Seeded });

        // Order totals: subtotal + 16% tax.
        mb.Entity<Order>().HasData(
            new Order { Id = 1, OrderNumber = "ORD-20261201-0001", Type = OrderType.DineIn, Status = OrderStatus.Paid, CustomerId = 2, DiningTableId = 3, CreatedByUserId = 5,
                Subtotal = 150.00m, Tax = 24.00m, Total = 174.00m, CreatedAt = new DateTime(2026, 12, 1, 17, 30, 0, DateTimeKind.Utc) },
            new Order { Id = 2, OrderNumber = "ORD-20261202-0001", Type = OrderType.Takeaway, Status = OrderStatus.Paid, CustomerId = 1, CreatedByUserId = 3,
                Subtotal = 81.00m, Tax = 12.96m, Total = 93.96m, CreatedAt = new DateTime(2026, 12, 2, 12, 15, 0, DateTimeKind.Utc) },
            new Order { Id = 3, OrderNumber = "ORD-20261203-0001", Type = OrderType.DineIn, Status = OrderStatus.Preparing, DiningTableId = 4, CreatedByUserId = 5,
                Subtotal = 104.00m, Tax = 16.64m, Total = 120.64m, Notes = "No onions on the tawook", CreatedAt = new DateTime(2026, 12, 3, 18, 5, 0, DateTimeKind.Utc) });

        mb.Entity<OrderItem>().HasData(
            new OrderItem { Id = 1, OrderId = 1, MenuItemId = 5, Quantity = 2, UnitPrice = 65, CreatedAt = Seeded },
            new OrderItem { Id = 2, OrderId = 1, MenuItemId = 8, Quantity = 2, UnitPrice = 10, CreatedAt = Seeded },
            new OrderItem { Id = 3, OrderId = 2, MenuItemId = 3, Quantity = 1, UnitPrice = 45, CreatedAt = Seeded },
            new OrderItem { Id = 4, OrderId = 2, MenuItemId = 7, Quantity = 2, UnitPrice = 18, CreatedAt = Seeded },
            new OrderItem { Id = 5, OrderId = 3, MenuItemId = 1, Quantity = 1, UnitPrice = 12, CreatedAt = Seeded },
            new OrderItem { Id = 6, OrderId = 3, MenuItemId = 6, Quantity = 2, UnitPrice = 38, Notes = "No onions", CreatedAt = Seeded },
            new OrderItem { Id = 7, OrderId = 3, MenuItemId = 9, Quantity = 2, UnitPrice = 8, CreatedAt = Seeded });

        mb.Entity<Payment>().HasData(
            new Payment { Id = 1, OrderId = 1, Amount = 174.00m, Method = PaymentMethod.Card, PaidAt = new DateTime(2026, 12, 1, 18, 40, 0, DateTimeKind.Utc), Reference = "POS-88231", ReceivedByUserId = 3, PointsAwarded = 174, CreatedAt = Seeded },
            new Payment { Id = 2, OrderId = 2, Amount = 93.96m, Method = PaymentMethod.Cash, PaidAt = new DateTime(2026, 12, 2, 12, 20, 0, DateTimeKind.Utc), ReceivedByUserId = 3, PointsAwarded = 93, CreatedAt = Seeded });
    }
}
