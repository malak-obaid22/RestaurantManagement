using Microsoft.EntityFrameworkCore;
using RestaurantManagement.Core.Entities;
using RestaurantManagement.Core.Interfaces.Repositories;

namespace RestaurantManagement.DataAccess.Repositories;

public class UserRepository : GenericRepository<User>, IUserRepository
{
    public UserRepository(AppDbContext context) : base(context) { }

    public Task<User?> GetByEmailWithRoleAsync(string email, CancellationToken ct = default) =>
        Set.Include(u => u.Role).FirstOrDefaultAsync(u => u.Email == email, ct);

    public Task<User?> GetByIdWithRoleAsync(int id, CancellationToken ct = default) =>
        Set.Include(u => u.Role).FirstOrDefaultAsync(u => u.Id == id, ct);
}

public class RefreshTokenRepository : GenericRepository<RefreshToken>, IRefreshTokenRepository
{
    public RefreshTokenRepository(AppDbContext context) : base(context) { }

    public Task<RefreshToken?> GetByHashWithUserAsync(string tokenHash, CancellationToken ct = default) =>
        Set.Include(t => t.User).ThenInclude(u => u.Role)
           .FirstOrDefaultAsync(t => t.TokenHash == tokenHash, ct);

    public async Task<bool> TryRevokeAsync(int tokenId, DateTime nowUtc, CancellationToken ct = default) =>
        await Set.Where(t => t.Id == tokenId && t.RevokedAt == null)
                 .ExecuteUpdateAsync(s => s.SetProperty(t => t.RevokedAt, nowUtc), ct) == 1;
}

public class OrderRepository : GenericRepository<Order>, IOrderRepository
{
    public OrderRepository(AppDbContext context) : base(context) { }

    public Task<Order?> GetWithItemsAsync(int id, CancellationToken ct = default) =>
        Set.Include(o => o.Items).Include(o => o.Payment).FirstOrDefaultAsync(o => o.Id == id, ct);

    public async Task<long> NextOrderSequenceAsync(CancellationToken ct = default)
    {
        // ToListAsync runs the SQL as written. SingleAsync would wrap it in a sub-query,
        // and SQL Server does not allow NEXT VALUE FOR inside a sub-query.
        var values = await Context.Database
            .SqlQueryRaw<long>($"SELECT NEXT VALUE FOR dbo.{AppDbContext.OrderNumberSequence} AS [Value]")
            .ToListAsync(ct);
        return values.Single();
    }
}

public class MenuItemRepository : GenericRepository<MenuItem>, IMenuItemRepository
{
    public MenuItemRepository(AppDbContext context) : base(context) { }

    public Task<MenuItem?> GetWithIngredientsAsync(int id, CancellationToken ct = default) =>
        Set.Include(m => m.Ingredients).FirstOrDefaultAsync(m => m.Id == id, ct);
}
