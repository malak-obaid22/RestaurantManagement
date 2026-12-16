using System.ComponentModel.DataAnnotations;
using RestaurantManagement.Core.Common;

namespace RestaurantManagement.Core.Dtos;

public class EmployeeDto
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string RoleName { get; set; } = string.Empty;
    public string Position { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public decimal MonthlySalary { get; set; }
    public DateTime HireDate { get; set; }
}

public class CreateEmployeeDto
{
    /// <summary>The login account of this employee (one-to-one).</summary>
    [Range(1, int.MaxValue)]
    public int UserId { get; set; }

    [Required, StringLength(60)]
    public string Position { get; set; } = string.Empty;

    [Required, Phone, StringLength(20)]
    public string Phone { get; set; } = string.Empty;

    [Range(0, 1_000_000)]
    public decimal MonthlySalary { get; set; }

    public DateTime HireDate { get; set; }
}

public class UpdateEmployeeDto
{
    [Required, StringLength(60)]
    public string Position { get; set; } = string.Empty;

    [Required, Phone, StringLength(20)]
    public string Phone { get; set; } = string.Empty;

    [Range(0, 1_000_000)]
    public decimal MonthlySalary { get; set; }

    public DateTime HireDate { get; set; }
}

public class EmployeeQuery : QueryParameters
{
    public string? Position { get; set; }
    public int? RoleId { get; set; }
    public decimal? MinSalary { get; set; }
    public decimal? MaxSalary { get; set; }
    public DateTime? HiredFrom { get; set; }
    public DateTime? HiredTo { get; set; }
}
