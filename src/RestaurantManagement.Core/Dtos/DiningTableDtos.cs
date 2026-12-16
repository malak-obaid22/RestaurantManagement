using System.ComponentModel.DataAnnotations;
using RestaurantManagement.Core.Common;
using RestaurantManagement.Core.Enums;

namespace RestaurantManagement.Core.Dtos;

public class DiningTableDto
{
    public int Id { get; set; }
    public int Number { get; set; }
    public int Seats { get; set; }
    public string Location { get; set; } = string.Empty;
    public TableStatus Status { get; set; }
}

public class CreateDiningTableDto
{
    [Range(1, 999)]
    public int Number { get; set; }

    [Range(1, 30)]
    public int Seats { get; set; }

    [Required, StringLength(40)]
    public string Location { get; set; } = string.Empty;

    [EnumDataType(typeof(TableStatus))]
    public TableStatus Status { get; set; } = TableStatus.Available;
}

public class UpdateDiningTableDto : CreateDiningTableDto { }

public class DiningTableQuery : QueryParameters
{
    public TableStatus? Status { get; set; }
    public int? MinSeats { get; set; }
    public string? Location { get; set; }
}
