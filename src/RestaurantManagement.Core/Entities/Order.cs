using RestaurantManagement.Core.Enums;

namespace RestaurantManagement.Core.Entities;

public class Order : BaseEntity
{
    public string OrderNumber { get; set; } = string.Empty;
    public OrderType Type { get; set; } = OrderType.DineIn;
    public OrderStatus Status { get; set; } = OrderStatus.Pending;
    public string? Notes { get; set; }

    public decimal Subtotal { get; set; }
    public decimal Tax { get; set; }
    public decimal Total { get; set; }

    public int? CustomerId { get; set; }
    public Customer? Customer { get; set; }

    public int? DiningTableId { get; set; }
    public DiningTable? DiningTable { get; set; }

    public int CreatedByUserId { get; set; }
    public User CreatedByUser { get; set; } = null!;

    public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();

    /// <summary>SQL Server rowversion: EF Core refuses to save if someone else changed the order in the meantime.</summary>
    public byte[] RowVersion { get; set; } = Array.Empty<byte>();

    // One-to-one: an order has at most one payment
    public Payment? Payment { get; set; }
}
