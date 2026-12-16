namespace RestaurantManagement.Core.Entities;

/// <summary>Base class for every table: integer key plus audit dates.</summary>
public abstract class BaseEntity
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
}
