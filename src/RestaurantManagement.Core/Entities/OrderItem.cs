namespace RestaurantManagement.Core.Entities;

/// <summary>Join table for the many-to-many Order &lt;-&gt; MenuItem, with quantity and the price at order time.</summary>
public class OrderItem : BaseEntity
{
    public int OrderId { get; set; }
    public Order Order { get; set; } = null!;

    public int MenuItemId { get; set; }
    public MenuItem MenuItem { get; set; } = null!;

    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public string? Notes { get; set; }
}
