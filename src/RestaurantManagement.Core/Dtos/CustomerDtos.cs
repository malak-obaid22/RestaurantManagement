using System.ComponentModel.DataAnnotations;
using RestaurantManagement.Core.Common;

namespace RestaurantManagement.Core.Dtos;

public class CustomerDto
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string? Email { get; set; }
    public int LoyaltyPoints { get; set; }
    public bool HasAccount { get; set; }
    public int ReservationCount { get; set; }
    public int OrderCount { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class CreateCustomerDto
{
    [Required, StringLength(100, MinimumLength = 2)]
    public string FullName { get; set; } = string.Empty;

    [Required, Phone, StringLength(20)]
    public string Phone { get; set; } = string.Empty;

    [EmailAddress, StringLength(150)]
    public string? Email { get; set; }
}

public class UpdateCustomerDto : CreateCustomerDto
{
    [Range(0, 100_000_000)]
    public int LoyaltyPoints { get; set; }
}

public class CustomerQuery : QueryParameters
{
    public int? MinLoyaltyPoints { get; set; }
    public bool? HasAccount { get; set; }
}
