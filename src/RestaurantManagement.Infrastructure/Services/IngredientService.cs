using System.Linq.Expressions;
using RestaurantManagement.Core.Dtos;
using RestaurantManagement.Core.Entities;
using RestaurantManagement.Core.Exceptions;
using RestaurantManagement.Core.Interfaces.Repositories;
using RestaurantManagement.Core.Interfaces.Services;
using RestaurantManagement.Infrastructure.Common;
using RestaurantManagement.Infrastructure.Mapping;

namespace RestaurantManagement.Infrastructure.Services;

public class IngredientService
    : CrudServiceBase<Ingredient, IngredientDto, CreateIngredientDto, UpdateIngredientDto, IngredientQuery>, IIngredientService
{
    public IngredientService(IUnitOfWork uow) : base(uow) { }

    protected override IGenericRepository<Ingredient> Repository => Uow.Ingredients;
    protected override string EntityName => "Ingredient";
    protected override Expression<Func<Ingredient, IngredientDto>> Projection => Projections.Ingredient;

    protected override IReadOnlyDictionary<string, Expression<Func<Ingredient, object>>> SortFields { get; } =
        new Dictionary<string, Expression<Func<Ingredient, object>>>
        {
            ["id"] = i => i.Id,
            ["name"] = i => i.Name,
            ["stockQuantity"] = i => i.StockQuantity,
            ["reorderLevel"] = i => i.ReorderLevel,
            ["costPerUnit"] = i => i.CostPerUnit,
            ["supplier"] = i => i.Supplier != null ? i.Supplier.Name : string.Empty
        };

    protected override IQueryable<Ingredient> ApplySearch(IQueryable<Ingredient> q, string term) =>
        q.Where(i => i.Name.Contains(term) || i.Unit.Contains(term)
                  || (i.Supplier != null && i.Supplier.Name.Contains(term)));

    protected override IQueryable<Ingredient> ApplyFilters(IQueryable<Ingredient> q, IngredientQuery f)
    {
        if (f.SupplierId.HasValue) q = q.Where(i => i.SupplierId == f.SupplierId);
        if (!string.IsNullOrWhiteSpace(f.Unit)) q = q.Where(i => i.Unit == f.Unit.Trim());
        if (f.LowStockOnly == true) q = q.Where(i => i.StockQuantity <= i.ReorderLevel);
        return q;
    }

    protected override async Task<Ingredient> BuildEntityAsync(CreateIngredientDto dto, CancellationToken ct)
    {
        var ingredient = new Ingredient();
        await MapAsync(ingredient, dto, ct);
        return ingredient;
    }

    protected override Task ApplyUpdateAsync(Ingredient ingredient, UpdateIngredientDto dto, CancellationToken ct) =>
        MapAsync(ingredient, dto, ct);

    private async Task MapAsync(Ingredient ingredient, CreateIngredientDto dto, CancellationToken ct)
    {
        var name = Normalize(dto.Name);
        if (await Uow.Ingredients.AnyAsync(i => i.Name == name && i.Id != ingredient.Id, ct))
            throw new ConflictException($"Ingredient '{name}' already exists.");

        if (dto.SupplierId.HasValue && !await Uow.Suppliers.AnyAsync(s => s.Id == dto.SupplierId, ct))
            throw new BadRequestException($"Supplier {dto.SupplierId} does not exist.");

        ingredient.Name = name;
        ingredient.Unit = Normalize(dto.Unit);
        ingredient.StockQuantity = dto.StockQuantity;
        ingredient.ReorderLevel = dto.ReorderLevel;
        ingredient.CostPerUnit = dto.CostPerUnit;
        ingredient.SupplierId = dto.SupplierId;
    }

    protected override async Task BeforeDeleteAsync(Ingredient ingredient, CancellationToken ct)
    {
        if (await Uow.MenuItems.AnyAsync(m => m.Ingredients.Any(x => x.IngredientId == ingredient.Id), ct))
            throw new ConflictException("This ingredient is used in a menu item recipe. Remove it from the recipes first.");
    }
}
