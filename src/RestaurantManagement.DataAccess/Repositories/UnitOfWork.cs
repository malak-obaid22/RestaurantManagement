using RestaurantManagement.Core.Entities;
using RestaurantManagement.Core.Interfaces.Repositories;

namespace RestaurantManagement.DataAccess.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;

    public UnitOfWork(AppDbContext context)
    {
        _context = context;
        Roles = new GenericRepository<Role>(context);
        Users = new UserRepository(context);
        RefreshTokens = new RefreshTokenRepository(context);
        Employees = new GenericRepository<Employee>(context);
        Customers = new GenericRepository<Customer>(context);
        Categories = new GenericRepository<Category>(context);
        MenuItems = new MenuItemRepository(context);
        Ingredients = new GenericRepository<Ingredient>(context);
        Suppliers = new GenericRepository<Supplier>(context);
        DiningTables = new GenericRepository<DiningTable>(context);
        Reservations = new GenericRepository<Reservation>(context);
        Orders = new OrderRepository(context);
        Payments = new GenericRepository<Payment>(context);
    }

    public IGenericRepository<Role> Roles { get; }
    public IUserRepository Users { get; }
    public IRefreshTokenRepository RefreshTokens { get; }
    public IGenericRepository<Employee> Employees { get; }
    public IGenericRepository<Customer> Customers { get; }
    public IGenericRepository<Category> Categories { get; }
    public IMenuItemRepository MenuItems { get; }
    public IGenericRepository<Ingredient> Ingredients { get; }
    public IGenericRepository<Supplier> Suppliers { get; }
    public IGenericRepository<DiningTable> DiningTables { get; }
    public IGenericRepository<Reservation> Reservations { get; }
    public IOrderRepository Orders { get; }
    public IGenericRepository<Payment> Payments { get; }

    public Task<int> SaveChangesAsync(CancellationToken ct = default) => _context.SaveChangesAsync(ct);
}
