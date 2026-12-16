using System.Linq.Expressions;
using RestaurantManagement.Core.Entities;

namespace RestaurantManagement.Core.Interfaces.Repositories;

public interface IGenericRepository<T> where T : class
{
    /// <summary>Read-only query (no tracking) for LINQ search, filter, sort and paging.</summary>
    IQueryable<T> Query();

    /// <summary>Tracked query, used when the result will be changed and saved.</summary>
    IQueryable<T> QueryTracked();

    Task<T?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<bool> AnyAsync(Expression<Func<T, bool>> predicate, CancellationToken ct = default);
    Task AddAsync(T entity, CancellationToken ct = default);
    void Update(T entity);
    void Remove(T entity);
}
