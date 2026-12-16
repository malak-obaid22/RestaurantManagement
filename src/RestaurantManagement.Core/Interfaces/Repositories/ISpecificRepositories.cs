using RestaurantManagement.Core.Entities;

namespace RestaurantManagement.Core.Interfaces.Repositories;

public interface IUserRepository : IGenericRepository<User>
{
    Task<User?> GetByEmailWithRoleAsync(string email, CancellationToken ct = default);
    Task<User?> GetByIdWithRoleAsync(int id, CancellationToken ct = default);
}

public interface IRefreshTokenRepository : IGenericRepository<RefreshToken>
{
    Task<RefreshToken?> GetByHashWithUserAsync(string tokenHash, CancellationToken ct = default);

    /// <summary>Revokes the token only if it is still active. Returns false if another request revoked it first.</summary>
    Task<bool> TryRevokeAsync(int tokenId, DateTime nowUtc, CancellationToken ct = default);
}

public interface IOrderRepository : IGenericRepository<Order>
{
    Task<Order?> GetWithItemsAsync(int id, CancellationToken ct = default);
    /// <summary>Next value of the OrderNumbers database sequence (atomic, safe with many cashiers at once).</summary>
    Task<long> NextOrderSequenceAsync(CancellationToken ct = default);
}

public interface IMenuItemRepository : IGenericRepository<MenuItem>
{
    Task<MenuItem?> GetWithIngredientsAsync(int id, CancellationToken ct = default);
}
