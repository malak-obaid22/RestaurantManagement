namespace RestaurantManagement.Core.Entities;

public class Ingredient : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Unit { get; set; } = string.Empty;   // kg, g, l, piece ...
    public decimal StockQuantity { get; set; }
    public decimal ReorderLevel { get; set; }
    public decimal CostPerUnit { get; set; }

    public int? SupplierId { get; set; }
    public Supplier? Supplier { get; set; }

    public ICollection<MenuItemIngredient> MenuItems { get; set; } = new List<MenuItemIngredient>();
}
