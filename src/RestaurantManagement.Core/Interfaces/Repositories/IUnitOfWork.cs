using RestaurantManagement.Core.Entities;

namespace RestaurantManagement.Core.Interfaces.Repositories;

/// <summary>One place to reach every repository and save all changes in one transaction.</summary>
public interface IUnitOfWork
{
    IGenericRepository<Role> Roles { get; }
    IUserRepository Users { get; }
    IRefreshTokenRepository RefreshTokens { get; }
    IGenericRepository<Employee> Employees { get; }
    IGenericRepository<Customer> Customers { get; }
    IGenericRepository<Category> Categories { get; }
    IMenuItemRepository MenuItems { get; }
    IGenericRepository<Ingredient> Ingredients { get; }
    IGenericRepository<Supplier> Suppliers { get; }
    IGenericRepository<DiningTable> DiningTables { get; }
    IGenericRepository<Reservation> Reservations { get; }
    IOrderRepository Orders { get; }
    IGenericRepository<Payment> Payments { get; }

    Task<int> SaveChangesAsync(CancellationToken ct = default);
}
