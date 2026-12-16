using System.ComponentModel.DataAnnotations;
using RestaurantManagement.Core.Common;
using RestaurantManagement.Core.Enums;

namespace RestaurantManagement.Core.Dtos;

public class ReservationDto
{
    public int Id { get; set; }
    public DateTime ReservedFor { get; set; }
    public int PartySize { get; set; }
    public ReservationStatus Status { get; set; }
    public string? Notes { get; set; }
    public int CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerPhone { get; set; } = string.Empty;
    public int DiningTableId { get; set; }
    public int TableNumber { get; set; }
}

public class CreateReservationDto
{
    /// <summary>Staff must send it. A logged-in customer can leave it empty (their own record is used).</summary>
    public int? CustomerId { get; set; }

    [Range(1, int.MaxValue)]
    public int DiningTableId { get; set; }

    public DateTime ReservedFor { get; set; }

    [Range(1, 30)]
    public int PartySize { get; set; }

    [StringLength(500)]
    public string? Notes { get; set; }
}

public class UpdateReservationDto
{
    [Range(1, int.MaxValue)]
    public int DiningTableId { get; set; }

    public DateTime ReservedFor { get; set; }

    [Range(1, 30)]
    public int PartySize { get; set; }

    [EnumDataType(typeof(ReservationStatus))]
    public ReservationStatus Status { get; set; }

    [StringLength(500)]
    public string? Notes { get; set; }
}

public class ReservationQuery : QueryParameters
{
    public ReservationStatus? Status { get; set; }
    public int? CustomerId { get; set; }
    public int? DiningTableId { get; set; }
    public DateTime? From { get; set; }
    public DateTime? To { get; set; }
}
