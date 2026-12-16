using System.ComponentModel.DataAnnotations;
using RestaurantManagement.Core.Common;

namespace RestaurantManagement.Core.Dtos;

public class IngredientDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Unit { get; set; } = string.Empty;
    public decimal StockQuantity { get; set; }
    public decimal ReorderLevel { get; set; }
    public decimal CostPerUnit { get; set; }
    public bool IsLowStock { get; set; }
    public int? SupplierId { get; set; }
    public string? SupplierName { get; set; }
}

public class CreateIngredientDto
{
    [Required, StringLength(80, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    [Required, StringLength(20)]
    public string Unit { get; set; } = string.Empty;

    [Range(0, 1_000_000)]
    public decimal StockQuantity { get; set; }

    [Range(0, 1_000_000)]
    public decimal ReorderLevel { get; set; }

    [Range(0, 1_000_000)]
    public decimal CostPerUnit { get; set; }

    public int? SupplierId { get; set; }
}

public class UpdateIngredientDto : CreateIngredientDto { }

public class IngredientQuery : QueryParameters
{
    public int? SupplierId { get; set; }
    public string? Unit { get; set; }
    public bool? LowStockOnly { get; set; }
}
