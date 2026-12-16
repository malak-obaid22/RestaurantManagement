namespace RestaurantManagement.Core.Entities;

public class RefreshToken : BaseEntity
{
    /// <summary>SHA-256 hash of the token. The plain token is only ever sent to the client.</summary>
    public string TokenHash { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
    public DateTime? RevokedAt { get; set; }
    public int? ReplacedById { get; set; }

    public int UserId { get; set; }
    public User User { get; set; } = null!;

    public bool IsActive(DateTime nowUtc) => RevokedAt == null && ExpiresAt > nowUtc;
}
