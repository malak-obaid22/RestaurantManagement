using Microsoft.AspNetCore.Identity;
using RestaurantManagement.Core.Entities;
using RestaurantManagement.Core.Interfaces.Services;

namespace RestaurantManagement.Infrastructure.Auth;

/// <summary>PBKDF2 (HMAC-SHA512, 100,000 rounds, random salt) from ASP.NET Core Identity. Plain passwords are never stored.</summary>
public class PasswordHasherService : IPasswordHasherService
{
    private static readonly User Dummy = new();
    private readonly PasswordHasher<User> _hasher = new();

    public string Hash(string password) => _hasher.HashPassword(Dummy, password);

    public bool Verify(string hash, string password)
    {
        try
        {
            return _hasher.VerifyHashedPassword(Dummy, hash, password) != PasswordVerificationResult.Failed;
        }
        catch (FormatException)
        {
            return false;
        }
    }
}
