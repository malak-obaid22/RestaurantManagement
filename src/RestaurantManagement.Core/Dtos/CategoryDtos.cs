using System.ComponentModel.DataAnnotations;
using RestaurantManagement.Core.Common;

namespace RestaurantManagement.Core.Dtos;

public class CategoryDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int DisplayOrder { get; set; }
    public int MenuItemCount { get; set; }
}

public class CreateCategoryDto
{
    [Required, StringLength(60, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    [StringLength(250)]
    public string? Description { get; set; }

    [Range(0, 1000)]
    public int DisplayOrder { get; set; }
}

public class UpdateCategoryDto : CreateCategoryDto { }

public class CategoryQuery : QueryParameters
{
    public bool? HasItems { get; set; }
}
