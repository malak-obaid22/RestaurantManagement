namespace RestaurantManagement.Core.Entities;

public class Role : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }

    /// <summary>Built-in roles are used by [Authorize] and cannot be renamed or deleted.</summary>
    public bool IsSystem { get; set; }

    public ICollection<User> Users { get; set; } = new List<User>();
}
