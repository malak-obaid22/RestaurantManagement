using System.ComponentModel.DataAnnotations;
using RestaurantManagement.Core.Common;

namespace RestaurantManagement.Core.Dtos;

public class MenuItemDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public bool IsAvailable { get; set; }
    public int PreparationMinutes { get; set; }
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public List<MenuItemIngredientDto> Ingredients { get; set; } = new();
}

public class MenuItemIngredientDto
{
    public int IngredientId { get; set; }
    public string IngredientName { get; set; } = string.Empty;
    public string Unit { get; set; } = string.Empty;
    public decimal QuantityRequired { get; set; }
}

public class RecipeLineDto
{
    [Range(1, int.MaxValue)]
    public int IngredientId { get; set; }

    [Range(0.001, 100_000)]
    public decimal QuantityRequired { get; set; }
}

public class CreateMenuItemDto
{
    [Required, StringLength(100, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Description { get; set; }

    [Range(0.01, 100_000)]
    public decimal Price { get; set; }

    public bool IsAvailable { get; set; } = true;

    [Range(0, 600)]
    public int PreparationMinutes { get; set; }

    [Range(1, int.MaxValue)]
    public int CategoryId { get; set; }

    /// <summary>The recipe. Optional; each ingredient may appear only once.</summary>
    public List<RecipeLineDto> Ingredients { get; set; } = new();
}

public class UpdateMenuItemDto : CreateMenuItemDto { }

public class MenuItemQuery : QueryParameters
{
    public int? CategoryId { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public bool? IsAvailable { get; set; }
    public int? MaxPreparationMinutes { get; set; }
    public int? IngredientId { get; set; }
}
