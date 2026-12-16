using RestaurantManagement.Core.Common;

namespace RestaurantManagement.Core.Interfaces.Services;

/// <summary>The five operations every module offers, plus search/paging/sorting/filtering through TQuery.</summary>
public interface ICrudService<TDto, in TCreate, in TUpdate, in TQuery>
    where TQuery : QueryParameters
{
    Task<PagedResult<TDto>> GetAllAsync(TQuery query, CancellationToken ct = default);
    Task<TDto> GetByIdAsync(int id, CancellationToken ct = default);
    Task<TDto> CreateAsync(TCreate dto, CancellationToken ct = default);
    Task<TDto> UpdateAsync(int id, TUpdate dto, CancellationToken ct = default);
    Task DeleteAsync(int id, CancellationToken ct = default);
}
