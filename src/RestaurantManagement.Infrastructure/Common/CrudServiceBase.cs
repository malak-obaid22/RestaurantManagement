using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using RestaurantManagement.Core.Common;
using RestaurantManagement.Core.Entities;
using RestaurantManagement.Core.Exceptions;
using RestaurantManagement.Core.Interfaces.Repositories;
using RestaurantManagement.Core.Interfaces.Services;

namespace RestaurantManagement.Infrastructure.Common;

/// <summary>
/// The shared steps of every module (template method pattern):
/// get all = scope -> search -> filter -> sort -> project to DTO -> page.
/// Each module service only fills in what is different (search fields, filters, validation, mapping).
/// </summary>
public abstract class CrudServiceBase<TEntity, TDto, TCreate, TUpdate, TQuery>
    : ICrudService<TDto, TCreate, TUpdate, TQuery>
    where TEntity : BaseEntity
    where TQuery : QueryParameters
{
    protected readonly IUnitOfWork Uow;

    protected CrudServiceBase(IUnitOfWork uow) => Uow = uow;

    protected abstract IGenericRepository<TEntity> Repository { get; }
    protected abstract string EntityName { get; }
    protected abstract Expression<Func<TEntity, TDto>> Projection { get; }
    protected abstract IReadOnlyDictionary<string, Expression<Func<TEntity, object>>> SortFields { get; }
    protected virtual Expression<Func<TEntity, object>> DefaultSort => e => e.Id;

    protected abstract IQueryable<TEntity> ApplySearch(IQueryable<TEntity> query, string term);
    protected virtual IQueryable<TEntity> ApplyFilters(IQueryable<TEntity> query, TQuery filter) => query;

    /// <summary>Limits what the caller can see (for example a customer sees only their own rows).</summary>
    protected virtual IQueryable<TEntity> ApplyScope(IQueryable<TEntity> query) => query;

    protected abstract Task<TEntity> BuildEntityAsync(TCreate dto, CancellationToken ct);
    protected abstract Task ApplyUpdateAsync(TEntity entity, TUpdate dto, CancellationToken ct);
    protected virtual Task BeforeDeleteAsync(TEntity entity, CancellationToken ct) => Task.CompletedTask;

    /// <summary>Loads the tracked entity for update/delete. Override to include child rows.</summary>
    protected virtual Task<TEntity?> LoadForChangeAsync(int id, CancellationToken ct) =>
        ApplyScope(Repository.QueryTracked()).FirstOrDefaultAsync(e => e.Id == id, ct);

    public virtual async Task<PagedResult<TDto>> GetAllAsync(TQuery query, CancellationToken ct = default)
    {
        var q = ApplyScope(Repository.Query());

        if (!string.IsNullOrWhiteSpace(query.Search))
            q = ApplySearch(q, query.Search.Trim());

        q = ApplyFilters(q, query);
        q = q.ApplySorting(query.SortBy, query.IsDescending, SortFields, DefaultSort);

        return await q.Select(Projection).ToPagedResultAsync(query.Page, query.PageSize, ct);
    }

    public virtual async Task<TDto> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var dto = await ApplyScope(Repository.Query())
            .Where(e => e.Id == id)
            .Select(Projection)
            .FirstOrDefaultAsync(ct);

        return dto ?? throw new NotFoundException(EntityName, id);
    }

    public virtual async Task<TDto> CreateAsync(TCreate dto, CancellationToken ct = default)
    {
        var entity = await BuildEntityAsync(dto, ct);
        await Repository.AddAsync(entity, ct);
        await Uow.SaveChangesAsync(ct);
        return await GetByIdAsync(entity.Id, ct);
    }

    public virtual async Task<TDto> UpdateAsync(int id, TUpdate dto, CancellationToken ct = default)
    {
        var entity = await LoadForChangeAsync(id, ct) ?? throw new NotFoundException(EntityName, id);
        await ApplyUpdateAsync(entity, dto, ct);
        await Uow.SaveChangesAsync(ct);
        return await GetByIdAsync(id, ct);
    }

    public virtual async Task DeleteAsync(int id, CancellationToken ct = default)
    {
        var entity = await LoadForChangeAsync(id, ct) ?? throw new NotFoundException(EntityName, id);
        await BeforeDeleteAsync(entity, ct);
        Repository.Remove(entity);
        await Uow.SaveChangesAsync(ct);
    }

    protected static string Normalize(string value) => value.Trim();
    protected static string NormalizeEmail(string value) => value.Trim().ToLowerInvariant();
}
