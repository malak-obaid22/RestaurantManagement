using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using RestaurantManagement.Core.Dtos;
using RestaurantManagement.Core.Entities;
using RestaurantManagement.Core.Exceptions;
using RestaurantManagement.Core.Interfaces.Repositories;
using RestaurantManagement.Core.Interfaces.Services;
using RestaurantManagement.Infrastructure.Common;
using RestaurantManagement.Infrastructure.Mapping;

namespace RestaurantManagement.Infrastructure.Services;

public class MenuItemService
    : CrudServiceBase<MenuItem, MenuItemDto, CreateMenuItemDto, UpdateMenuItemDto, MenuItemQuery>, IMenuItemService
{
    public MenuItemService(IUnitOfWork uow) : base(uow) { }

    protected override IGenericRepository<MenuItem> Repository => Uow.MenuItems;
    protected override string EntityName => "Menu item";
    protected override Expression<Func<MenuItem, MenuItemDto>> Projection => Projections.MenuItem;

    protected override IReadOnlyDictionary<string, Expression<Func<MenuItem, object>>> SortFields { get; } =
        new Dictionary<string, Expression<Func<MenuItem, object>>>
        {
            ["id"] = m => m.Id,
            ["name"] = m => m.Name,
            ["price"] = m => m.Price,
            ["category"] = m => m.Category.Name,
            ["preparationMinutes"] = m => m.PreparationMinutes,
            ["createdAt"] = m => m.CreatedAt
        };

    protected override IQueryable<MenuItem> ApplySearch(IQueryable<MenuItem> q, string term) =>
        q.Where(m => m.Name.Contains(term)
                  || (m.Description != null && m.Description.Contains(term))
                  || m.Category.Name.Contains(term));

    protected override IQueryable<MenuItem> ApplyFilters(IQueryable<MenuItem> q, MenuItemQuery f)
    {
        if (f.MinPrice.HasValue && f.MaxPrice.HasValue && f.MinPrice > f.MaxPrice)
            throw new BadRequestException("minPrice cannot be greater than maxPrice.");

        if (f.CategoryId.HasValue) q = q.Where(m => m.CategoryId == f.CategoryId);
        if (f.MinPrice.HasValue) q = q.Where(m => m.Price >= f.MinPrice);
        if (f.MaxPrice.HasValue) q = q.Where(m => m.Price <= f.MaxPrice);
        if (f.IsAvailable.HasValue) q = q.Where(m => m.IsAvailable == f.IsAvailable);
        if (f.MaxPreparationMinutes.HasValue) q = q.Where(m => m.PreparationMinutes <= f.MaxPreparationMinutes);
        if (f.IngredientId.HasValue) q = q.Where(m => m.Ingredients.Any(i => i.IngredientId == f.IngredientId));
        return q;
    }

    protected override Task<MenuItem?> LoadForChangeAsync(int id, CancellationToken ct) =>
        Uow.MenuItems.GetWithIngredientsAsync(id, ct);

    protected override async Task<MenuItem> BuildEntityAsync(CreateMenuItemDto dto, CancellationToken ct)
    {
        var item = new MenuItem();
        await MapAsync(item, dto, ct);
        return item;
    }

    protected override Task ApplyUpdateAsync(MenuItem item, UpdateMenuItemDto dto, CancellationToken ct) =>
        MapAsync(item, dto, ct);

    private async Task MapAsync(MenuItem item, CreateMenuItemDto dto, CancellationToken ct)
    {
        var name = Normalize(dto.Name);

        if (!await Uow.Categories.AnyAsync(c => c.Id == dto.CategoryId, ct))
            throw new BadRequestException($"Category {dto.CategoryId} does not exist.");

        if (await Uow.MenuItems.AnyAsync(m => m.CategoryId == dto.CategoryId && m.Name == name && m.Id != item.Id, ct))
            throw new ConflictException($"'{name}' already exists in this category.");

        await ValidateRecipeAsync(dto.Ingredients, ct);

        item.Name = name;
        item.Description = dto.Description?.Trim();
        item.Price = dto.Price;
        item.IsAvailable = dto.IsAvailable;
        item.PreparationMinutes = dto.PreparationMinutes;
        item.CategoryId = dto.CategoryId;

        SyncRecipe(item, dto.Ingredients);
    }

    private async Task ValidateRecipeAsync(List<RecipeLineDto> lines, CancellationToken ct)
    {
        var duplicates = lines.GroupBy(l => l.IngredientId).Where(g => g.Count() > 1).Select(g => g.Key).ToList();
        if (duplicates.Count > 0)
            throw new BadRequestException("Each ingredient can appear only once in a recipe.",
                duplicates.Select(id => $"Ingredient {id} is listed more than once."));

        var ids = lines.Select(l => l.IngredientId).ToList();
        var found = await Uow.Ingredients.Query().Where(i => ids.Contains(i.Id)).Select(i => i.Id).ToListAsync(ct);
        var missing = ids.Except(found).ToList();
        if (missing.Count > 0)
            throw new BadRequestException("Some ingredients do not exist.", missing.Select(id => $"Ingredient {id} was not found."));
    }

    /// <summary>Updates the many-to-many rows in place: change quantities, remove old lines, add new ones.</summary>
    private static void SyncRecipe(MenuItem item, List<RecipeLineDto> lines)
    {
        var wanted = lines.ToDictionary(l => l.IngredientId, l => l.QuantityRequired);

        foreach (var existing in item.Ingredients.ToList())
        {
            if (wanted.TryGetValue(existing.IngredientId, out var qty))
            {
                existing.QuantityRequired = qty;
                wanted.Remove(existing.IngredientId);
            }
            else
            {
                item.Ingredients.Remove(existing);
            }
        }

        foreach (var (ingredientId, qty) in wanted)
            item.Ingredients.Add(new MenuItemIngredient { IngredientId = ingredientId, QuantityRequired = qty });
    }

    protected override async Task BeforeDeleteAsync(MenuItem item, CancellationToken ct)
    {
        if (await Uow.Orders.AnyAsync(o => o.Items.Any(i => i.MenuItemId == item.Id), ct))
            throw new ConflictException("This menu item appears in past orders. Set isAvailable = false instead of deleting it.");
    }
}
