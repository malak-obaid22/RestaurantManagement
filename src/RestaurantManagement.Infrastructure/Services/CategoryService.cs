using System.Linq.Expressions;
using RestaurantManagement.Core.Dtos;
using RestaurantManagement.Core.Entities;
using RestaurantManagement.Core.Exceptions;
using RestaurantManagement.Core.Interfaces.Repositories;
using RestaurantManagement.Core.Interfaces.Services;
using RestaurantManagement.Infrastructure.Common;
using RestaurantManagement.Infrastructure.Mapping;

namespace RestaurantManagement.Infrastructure.Services;

public class CategoryService
    : CrudServiceBase<Category, CategoryDto, CreateCategoryDto, UpdateCategoryDto, CategoryQuery>, ICategoryService
{
    public CategoryService(IUnitOfWork uow) : base(uow) { }

    protected override IGenericRepository<Category> Repository => Uow.Categories;
    protected override string EntityName => "Category";
    protected override Expression<Func<Category, CategoryDto>> Projection => Projections.Category;
    protected override Expression<Func<Category, object>> DefaultSort => c => c.DisplayOrder;

    protected override IReadOnlyDictionary<string, Expression<Func<Category, object>>> SortFields { get; } =
        new Dictionary<string, Expression<Func<Category, object>>>
        {
            ["id"] = c => c.Id,
            ["name"] = c => c.Name,
            ["displayOrder"] = c => c.DisplayOrder,
            ["menuItemCount"] = c => c.MenuItems.Count
        };

    protected override IQueryable<Category> ApplySearch(IQueryable<Category> q, string term) =>
        q.Where(c => c.Name.Contains(term) || (c.Description != null && c.Description.Contains(term)));

    protected override IQueryable<Category> ApplyFilters(IQueryable<Category> q, CategoryQuery f)
    {
        if (f.HasItems == true) q = q.Where(c => c.MenuItems.Any());
        if (f.HasItems == false) q = q.Where(c => !c.MenuItems.Any());
        return q;
    }

    protected override async Task<Category> BuildEntityAsync(CreateCategoryDto dto, CancellationToken ct)
    {
        var name = Normalize(dto.Name);
        if (await Uow.Categories.AnyAsync(c => c.Name == name, ct))
            throw new ConflictException($"Category '{name}' already exists.");

        return new Category { Name = name, Description = dto.Description?.Trim(), DisplayOrder = dto.DisplayOrder };
    }

    protected override async Task ApplyUpdateAsync(Category category, UpdateCategoryDto dto, CancellationToken ct)
    {
        var name = Normalize(dto.Name);
        if (await Uow.Categories.AnyAsync(c => c.Name == name && c.Id != category.Id, ct))
            throw new ConflictException($"Category '{name}' already exists.");

        category.Name = name;
        category.Description = dto.Description?.Trim();
        category.DisplayOrder = dto.DisplayOrder;
    }

    protected override async Task BeforeDeleteAsync(Category category, CancellationToken ct)
    {
        if (await Uow.MenuItems.AnyAsync(m => m.CategoryId == category.Id, ct))
            throw new ConflictException("This category still has menu items. Move or delete them first.");
    }
}
