namespace RestaurantManagement.Core.Entities;

/// <summary>Join table for the many-to-many MenuItem &lt;-&gt; Ingredient, with the quantity per portion.</summary>
public class MenuItemIngredient
{
    public int MenuItemId { get; set; }
    public MenuItem MenuItem { get; set; } = null!;

    public int IngredientId { get; set; }
    public Ingredient Ingredient { get; set; } = null!;

    public decimal QuantityRequired { get; set; }
}
