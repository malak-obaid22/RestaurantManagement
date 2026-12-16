using System.Linq.Expressions;
using RestaurantManagement.Core.Dtos;
using RestaurantManagement.Core.Entities;
using RestaurantManagement.Core.Exceptions;
using RestaurantManagement.Core.Interfaces.Repositories;
using RestaurantManagement.Core.Interfaces.Services;
using RestaurantManagement.Infrastructure.Common;
using RestaurantManagement.Infrastructure.Mapping;

namespace RestaurantManagement.Infrastructure.Services;

public class SupplierService
    : CrudServiceBase<Supplier, SupplierDto, CreateSupplierDto, UpdateSupplierDto, SupplierQuery>, ISupplierService
{
    public SupplierService(IUnitOfWork uow) : base(uow) { }

    protected override IGenericRepository<Supplier> Repository => Uow.Suppliers;
    protected override string EntityName => "Supplier";
    protected override Expression<Func<Supplier, SupplierDto>> Projection => Projections.Supplier;

    protected override IReadOnlyDictionary<string, Expression<Func<Supplier, object>>> SortFields { get; } =
        new Dictionary<string, Expression<Func<Supplier, object>>>
        {
            ["id"] = s => s.Id,
            ["name"] = s => s.Name,
            ["ingredientCount"] = s => s.Ingredients.Count,
            ["createdAt"] = s => s.CreatedAt
        };

    protected override IQueryable<Supplier> ApplySearch(IQueryable<Supplier> q, string term) =>
        q.Where(s => s.Name.Contains(term)
                  || (s.ContactName != null && s.ContactName.Contains(term))
                  || s.Phone.Contains(term)
                  || (s.Email != null && s.Email.Contains(term)));

    protected override IQueryable<Supplier> ApplyFilters(IQueryable<Supplier> q, SupplierQuery f)
    {
        if (f.HasIngredients == true) q = q.Where(s => s.Ingredients.Any());
        if (f.HasIngredients == false) q = q.Where(s => !s.Ingredients.Any());
        return q;
    }

    protected override async Task<Supplier> BuildEntityAsync(CreateSupplierDto dto, CancellationToken ct)
    {
        var supplier = new Supplier();
        await MapAsync(supplier, dto, ct);
        return supplier;
    }

    protected override Task ApplyUpdateAsync(Supplier supplier, UpdateSupplierDto dto, CancellationToken ct) =>
        MapAsync(supplier, dto, ct);

    private async Task MapAsync(Supplier supplier, CreateSupplierDto dto, CancellationToken ct)
    {
        var name = Normalize(dto.Name);
        if (await Uow.Suppliers.AnyAsync(s => s.Name == name && s.Id != supplier.Id, ct))
            throw new ConflictException($"Supplier '{name}' already exists.");

        supplier.Name = name;
        supplier.ContactName = dto.ContactName?.Trim();
        supplier.Phone = Normalize(dto.Phone);
        supplier.Email = dto.Email is null ? null : NormalizeEmail(dto.Email);
        supplier.Address = dto.Address?.Trim();
    }

    // Deleting a supplier keeps its ingredients; their SupplierId becomes NULL (ON DELETE SET NULL).
}
