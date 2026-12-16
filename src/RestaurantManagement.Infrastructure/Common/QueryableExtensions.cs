using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using RestaurantManagement.Core.Common;
using RestaurantManagement.Core.Exceptions;

namespace RestaurantManagement.Infrastructure.Common;

public static class QueryableExtensions
{
    /// <summary>
    /// Sorts by a field name that the client sends (?sortBy=price&amp;sortDirection=desc).
    /// Only names in the allowed map are accepted, so the client can never sort by an arbitrary column.
    /// </summary>
    public static IQueryable<T> ApplySorting<T>(
        this IQueryable<T> query,
        string? sortBy,
        bool descending,
        IReadOnlyDictionary<string, Expression<Func<T, object>>> allowedFields,
        Expression<Func<T, object>> defaultSort)
    {
        var key = sortBy?.Trim();
        Expression<Func<T, object>> selector;

        if (string.IsNullOrEmpty(key))
        {
            selector = defaultSort;
        }
        else
        {
            var match = allowedFields.FirstOrDefault(f => string.Equals(f.Key, key, StringComparison.OrdinalIgnoreCase));
            if (match.Value is null)
                throw new BadRequestException($"Cannot sort by '{key}'.",
                    new[] { $"Allowed sortBy values: {string.Join(", ", allowedFields.Keys)}." });
            selector = match.Value;
        }

        return descending ? query.OrderByDescending(selector) : query.OrderBy(selector);
    }

    public static async Task<PagedResult<T>> ToPagedResultAsync<T>(
        this IQueryable<T> query, int page, int pageSize, CancellationToken ct = default)
    {
        var total = await query.CountAsync(ct);
        var items = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(ct);

        return new PagedResult<T> { Items = items, Page = page, PageSize = pageSize, TotalCount = total };
    }
}
