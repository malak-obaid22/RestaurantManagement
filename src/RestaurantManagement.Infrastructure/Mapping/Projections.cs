using System.Linq.Expressions;
using RestaurantManagement.Core.Dtos;
using RestaurantManagement.Core.Entities;
using RestaurantManagement.Core.Enums;

namespace RestaurantManagement.Infrastructure.Mapping;

/// <summary>
/// Entity -> DTO mapping written as LINQ expressions.
/// EF Core turns them into SQL, so only the needed columns are read and no entity leaves the service layer.
/// </summary>
public static class Projections
{
    public static readonly Expression<Func<Role, RoleDto>> Role = r => new RoleDto
    {
        Id = r.Id,
        Name = r.Name,
        Description = r.Description,
        IsSystem = r.IsSystem,
        UserCount = r.Users.Count
    };

    public static readonly Expression<Func<User, UserDto>> User = u => new UserDto
    {
        Id = u.Id,
        FullName = u.FullName,
        Email = u.Email,
        IsActive = u.IsActive,
        RoleId = u.RoleId,
        RoleName = u.Role.Name,
        CreatedAt = u.CreatedAt
    };

    public static readonly Expression<Func<Employee, EmployeeDto>> Employee = e => new EmployeeDto
    {
        Id = e.Id,
        UserId = e.UserId,
        FullName = e.User.FullName,
        Email = e.User.Email,
        RoleName = e.User.Role.Name,
        Position = e.Position,
        Phone = e.Phone,
        MonthlySalary = e.MonthlySalary,
        HireDate = e.HireDate
    };

    public static readonly Expression<Func<Customer, CustomerDto>> Customer = c => new CustomerDto
    {
        Id = c.Id,
        FullName = c.FullName,
        Phone = c.Phone,
        Email = c.Email,
        LoyaltyPoints = c.LoyaltyPoints,
        HasAccount = c.UserId != null,
        ReservationCount = c.Reservations.Count,
        OrderCount = c.Orders.Count,
        CreatedAt = c.CreatedAt
    };

    public static readonly Expression<Func<Category, CategoryDto>> Category = c => new CategoryDto
    {
        Id = c.Id,
        Name = c.Name,
        Description = c.Description,
        DisplayOrder = c.DisplayOrder,
        MenuItemCount = c.MenuItems.Count
    };

    public static readonly Expression<Func<MenuItem, MenuItemDto>> MenuItem = m => new MenuItemDto
    {
        Id = m.Id,
        Name = m.Name,
        Description = m.Description,
        Price = m.Price,
        IsAvailable = m.IsAvailable,
        PreparationMinutes = m.PreparationMinutes,
        CategoryId = m.CategoryId,
        CategoryName = m.Category.Name,
        Ingredients = m.Ingredients
            .OrderBy(i => i.Ingredient.Name)
            .Select(i => new MenuItemIngredientDto
            {
                IngredientId = i.IngredientId,
                IngredientName = i.Ingredient.Name,
                Unit = i.Ingredient.Unit,
                QuantityRequired = i.QuantityRequired
            }).ToList()
    };

    public static readonly Expression<Func<Ingredient, IngredientDto>> Ingredient = i => new IngredientDto
    {
        Id = i.Id,
        Name = i.Name,
        Unit = i.Unit,
        StockQuantity = i.StockQuantity,
        ReorderLevel = i.ReorderLevel,
        CostPerUnit = i.CostPerUnit,
        IsLowStock = i.StockQuantity <= i.ReorderLevel,
        SupplierId = i.SupplierId,
        SupplierName = i.Supplier != null ? i.Supplier.Name : null
    };

    public static readonly Expression<Func<Supplier, SupplierDto>> Supplier = s => new SupplierDto
    {
        Id = s.Id,
        Name = s.Name,
        ContactName = s.ContactName,
        Phone = s.Phone,
        Email = s.Email,
        Address = s.Address,
        IngredientCount = s.Ingredients.Count
    };

    public static readonly Expression<Func<DiningTable, DiningTableDto>> DiningTable = t => new DiningTableDto
    {
        Id = t.Id,
        Number = t.Number,
        Seats = t.Seats,
        Location = t.Location,
        Status = t.Status
    };

    public static readonly Expression<Func<Reservation, ReservationDto>> Reservation = r => new ReservationDto
    {
        Id = r.Id,
        ReservedFor = r.ReservedFor,
        PartySize = r.PartySize,
        Status = r.Status,
        Notes = r.Notes,
        CustomerId = r.CustomerId,
        CustomerName = r.Customer.FullName,
        CustomerPhone = r.Customer.Phone,
        DiningTableId = r.DiningTableId,
        TableNumber = r.DiningTable.Number
    };

    public static readonly Expression<Func<Order, OrderDto>> Order = o => new OrderDto
    {
        Id = o.Id,
        OrderNumber = o.OrderNumber,
        Type = o.Type,
        Status = o.Status,
        Notes = o.Notes,
        Subtotal = o.Subtotal,
        Tax = o.Tax,
        Total = o.Total,
        CustomerId = o.CustomerId,
        CustomerName = o.Customer != null ? o.Customer.FullName : null,
        DiningTableId = o.DiningTableId,
        TableNumber = o.DiningTable != null ? o.DiningTable.Number : null,
        CreatedByUserId = o.CreatedByUserId,
        CreatedByName = o.CreatedByUser.FullName,
        CreatedAt = o.CreatedAt,
        IsPaid = o.Status == OrderStatus.Paid,
        Items = o.Items
            .OrderBy(i => i.Id)
            .Select(i => new OrderItemDto
            {
                Id = i.Id,
                MenuItemId = i.MenuItemId,
                MenuItemName = i.MenuItem.Name,
                Quantity = i.Quantity,
                UnitPrice = i.UnitPrice,
                LineTotal = i.UnitPrice * i.Quantity,
                Notes = i.Notes
            }).ToList()
    };

    public static readonly Expression<Func<Payment, PaymentDto>> Payment = p => new PaymentDto
    {
        Id = p.Id,
        OrderId = p.OrderId,
        OrderNumber = p.Order.OrderNumber,
        OrderTotal = p.Order.Total,
        Amount = p.Amount,
        ChangeDue = p.Amount - p.Order.Total,
        Method = p.Method,
        PaidAt = p.PaidAt,
        Reference = p.Reference,
        ReceivedByUserId = p.ReceivedByUserId,
        ReceivedByName = p.ReceivedByUser.FullName
    };
}
