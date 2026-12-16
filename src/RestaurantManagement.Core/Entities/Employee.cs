namespace RestaurantManagement.Core.Entities;

public class Employee : BaseEntity
{
    public string Position { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public decimal MonthlySalary { get; set; }
    public DateTime HireDate { get; set; }

    // One-to-one with User (UserId is unique)
    public int UserId { get; set; }
    public User User { get; set; } = null!;
}
