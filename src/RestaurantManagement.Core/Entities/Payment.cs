using RestaurantManagement.Core.Enums;

namespace RestaurantManagement.Core.Entities;

public class Payment : BaseEntity
{
    public decimal Amount { get; set; }
    public PaymentMethod Method { get; set; }
    public DateTime PaidAt { get; set; }
    public string? Reference { get; set; }

    /// <summary>Loyalty points given for this payment, so a refund takes back exactly the same amount.</summary>
    public int PointsAwarded { get; set; }

    // One-to-one with Order (OrderId is unique)
    public int OrderId { get; set; }
    public Order Order { get; set; } = null!;

    public int ReceivedByUserId { get; set; }
    public User ReceivedByUser { get; set; } = null!;
}
