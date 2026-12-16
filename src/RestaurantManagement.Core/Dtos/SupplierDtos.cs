using System.ComponentModel.DataAnnotations;
using RestaurantManagement.Core.Common;

namespace RestaurantManagement.Core.Dtos;

public class SupplierDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? ContactName { get; set; }
    public string Phone { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Address { get; set; }
    public int IngredientCount { get; set; }
}

public class CreateSupplierDto
{
    [Required, StringLength(100, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    [StringLength(100)]
    public string? ContactName { get; set; }

    [Required, Phone, StringLength(20)]
    public string Phone { get; set; } = string.Empty;

    [EmailAddress, StringLength(150)]
    public string? Email { get; set; }

    [StringLength(250)]
    public string? Address { get; set; }
}

public class UpdateSupplierDto : CreateSupplierDto { }

public class SupplierQuery : QueryParameters
{
    public bool? HasIngredients { get; set; }
}
