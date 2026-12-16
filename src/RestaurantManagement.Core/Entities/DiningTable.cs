using RestaurantManagement.Core.Enums;

namespace RestaurantManagement.Core.Entities;

public class DiningTable : BaseEntity
{
    public int Number { get; set; }
    public int Seats { get; set; }
    public string Location { get; set; } = string.Empty;  // Indoor, Terrace, VIP ...
    public TableStatus Status { get; set; } = TableStatus.Available;

    public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
    public ICollection<Order> Orders { get; set; } = new List<Order>();
}
