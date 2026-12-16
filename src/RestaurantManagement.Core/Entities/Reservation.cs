using RestaurantManagement.Core.Enums;

namespace RestaurantManagement.Core.Entities;

public class Reservation : BaseEntity
{
    public DateTime ReservedFor { get; set; }
    public int PartySize { get; set; }
    public ReservationStatus Status { get; set; } = ReservationStatus.Pending;
    public string? Notes { get; set; }

    public int CustomerId { get; set; }
    public Customer Customer { get; set; } = null!;

    public int DiningTableId { get; set; }
    public DiningTable DiningTable { get; set; } = null!;
}
