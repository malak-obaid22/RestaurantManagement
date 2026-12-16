namespace RestaurantManagement.Core.Entities;

public class MenuItem : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public bool IsAvailable { get; set; } = true;
    public int PreparationMinutes { get; set; }

    public int CategoryId { get; set; }
    public Category Category { get; set; } = null!;

    // Many-to-many with Ingredient through MenuItemIngredient (the recipe)
    public ICollection<MenuItemIngredient> Ingredients { get; set; } = new List<MenuItemIngredient>();

    // Many-to-many with Order through OrderItem
    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}
