namespace RestaurantManagement.Core.Interfaces.Services;

/// <summary>Who is calling the API (read from the JWT claims).</summary>
public interface ICurrentUserService
{
    int? UserId { get; }
    string? Email { get; }
    string? Role { get; }
    bool IsInRole(string role);
}

/// <summary>Creates JWT access tokens and random refresh tokens.</summary>
public interface ITokenService
{
    (string Token, DateTime ExpiresAt) CreateAccessToken(RestaurantManagement.Core.Entities.User user, string roleName);
    (string Token, string TokenHash, DateTime ExpiresAt) CreateRefreshToken();
    string HashRefreshToken(string token);
}
