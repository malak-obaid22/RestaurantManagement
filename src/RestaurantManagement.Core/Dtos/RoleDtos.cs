using System.ComponentModel.DataAnnotations;
using RestaurantManagement.Core.Common;

namespace RestaurantManagement.Core.Dtos;

public class RoleDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsSystem { get; set; }
    public int UserCount { get; set; }
}

public class CreateRoleDto
{
    [Required, StringLength(50, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    [StringLength(250)]
    public string? Description { get; set; }
}

public class UpdateRoleDto : CreateRoleDto { }

public class RoleQuery : QueryParameters
{
    public bool? IsSystem { get; set; }
}
