namespace RestaurantManagement.Core.Entities;

public class User : BaseEntity
{
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;

    public int RoleId { get; set; }
    public Role Role { get; set; } = null!;

    // One-to-one (optional): a staff user can have an employee record,
    // a customer user can have a customer record.
    public Employee? Employee { get; set; }
    public Customer? Customer { get; set; }

    public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
    public ICollection<Order> CreatedOrders { get; set; } = new List<Order>();
}
