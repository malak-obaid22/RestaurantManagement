using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using RestaurantManagement.Core.Constants;
using RestaurantManagement.Core.Dtos;
using RestaurantManagement.Core.Entities;
using RestaurantManagement.Core.Exceptions;
using RestaurantManagement.Core.Interfaces.Repositories;
using RestaurantManagement.Core.Interfaces.Services;
using RestaurantManagement.Infrastructure.Mapping;

namespace RestaurantManagement.Infrastructure.Services;

public class AuthService : IAuthService
{
    // Used to spend the same time on unknown emails as on wrong passwords.
    private const string DummyHash = "AQAAAAIAAYagAAAAEJNgUFY0Gva94ot7zpLIhHTsdNhF6JREhUVJfm+Jb9p5NjqDLInLwOwBJ2Lmuj1tPA==";

    private readonly IUnitOfWork _uow;
    private readonly IPasswordHasherService _hasher;
    private readonly ITokenService _tokens;
    private readonly ICurrentUserService _currentUser;
    private readonly ILogger<AuthService> _logger;

    public AuthService(IUnitOfWork uow, IPasswordHasherService hasher, ITokenService tokens,
        ICurrentUserService currentUser, ILogger<AuthService> logger)
    {
        _uow = uow;
        _hasher = hasher;
        _tokens = tokens;
        _currentUser = currentUser;
        _logger = logger;
    }

    /// <summary>Public sign-up creates a Customer account together with its customer record.</summary>
    public async Task<AuthResponseDto> RegisterAsync(RegisterDto dto, CancellationToken ct = default)
    {
        var email = dto.Email.Trim().ToLowerInvariant();
        var phone = dto.Phone.Trim();

        if (await _uow.Users.AnyAsync(u => u.Email == email, ct))
            throw new ConflictException("This email is already registered.");

        var customerRole = await _uow.Roles.Query().FirstOrDefaultAsync(r => r.Name == AppRoles.Customer, ct)
            ?? throw new InvalidOperationException("The Customer role is missing. Run the database migrations.");

        // A phone number already on file is never linked automatically: anyone could type it in
        // and take over that customer's reservations. Staff can merge the records if needed.
        if (await _uow.Customers.AnyAsync(c => c.Phone == phone, ct))
            throw new ConflictException("This phone number is already on file. Please ask the restaurant staff to link it to your account.");

        var user = new User
        {
            FullName = dto.FullName.Trim(),
            Email = email,
            PasswordHash = _hasher.Hash(dto.Password),
            RoleId = customerRole.Id,
            IsActive = true
        };
        await _uow.Users.AddAsync(user, ct);

        var customer = new Customer { FullName = user.FullName, Phone = phone, Email = email, User = user };
        await _uow.Customers.AddAsync(customer, ct);

        var response = await IssueTokensAsync(user, customerRole.Name, ct);
        _logger.LogInformation("New customer account registered: user {UserId}", user.Id);
        return response;
    }

    public async Task<AuthResponseDto> LoginAsync(LoginDto dto, CancellationToken ct = default)
    {
        var email = dto.Email.Trim().ToLowerInvariant();
        var user = await _uow.Users.GetByEmailWithRoleAsync(email, ct);

        if (user is null)
        {
            _hasher.Verify(DummyHash, dto.Password);
            _logger.LogWarning("Failed login for unknown email");
            throw new UnauthorizedException("Invalid email or password.");
        }

        if (!_hasher.Verify(user.PasswordHash, dto.Password))
        {
            _logger.LogWarning("Failed login for user {UserId}", user.Id);
            throw new UnauthorizedException("Invalid email or password.");
        }

        if (!user.IsActive)
            throw new UnauthorizedException("This account is disabled.");

        return await IssueTokensAsync(user, user.Role.Name, ct);
    }

    /// <summary>Refresh token rotation: the old token is revoked and a new pair is issued.
    /// If a revoked token is used again, all sessions of that user are revoked (likely theft).</summary>
    public async Task<AuthResponseDto> RefreshAsync(string refreshToken, CancellationToken ct = default)
    {
        var hash = _tokens.HashRefreshToken(refreshToken);
        var stored = await _uow.RefreshTokens.GetByHashWithUserAsync(hash, ct)
            ?? throw new UnauthorizedException("Invalid refresh token.");

        var now = DateTime.UtcNow;
        if (stored.ExpiresAt <= now)
            throw new UnauthorizedException("Refresh token expired. Please log in again.");

        // The conditional UPDATE also catches two requests racing with the same token.
        if (stored.RevokedAt is not null || !await _uow.RefreshTokens.TryRevokeAsync(stored.Id, now, ct))
        {
            _logger.LogWarning("Revoked refresh token reused for user {UserId}; revoking all sessions", stored.UserId);
            await RevokeAllAsync(stored.UserId, now, ct);
            await _uow.SaveChangesAsync(ct);
            throw new UnauthorizedException("Invalid refresh token.");
        }

        if (!stored.User.IsActive)
            throw new UnauthorizedException("This account is disabled.");

        var response = await IssueTokensAsync(stored.User, stored.User.Role.Name, ct, stored);
        return response;
    }

    public async Task LogoutAsync(string refreshToken, CancellationToken ct = default)
    {
        var hash = _tokens.HashRefreshToken(refreshToken);
        var stored = await _uow.RefreshTokens.GetByHashWithUserAsync(hash, ct);

        // Same answer whether or not the token exists, but only revoke the caller's own token.
        if (stored is null || stored.UserId != _currentUser.UserId || stored.RevokedAt is not null) return;

        stored.RevokedAt = DateTime.UtcNow;
        await _uow.SaveChangesAsync(ct);
    }

    public async Task<UserDto> GetCurrentUserAsync(CancellationToken ct = default)
    {
        var id = _currentUser.UserId ?? throw new UnauthorizedException("Login required.");
        return await _uow.Users.Query().Where(u => u.Id == id).Select(Projections.User).FirstOrDefaultAsync(ct)
            ?? throw new NotFoundException("User", id);
    }

    private async Task<AuthResponseDto> IssueTokensAsync(User user, string roleName, CancellationToken ct, RefreshToken? replaces = null)
    {
        var refresh = _tokens.CreateRefreshToken();
        var entity = new RefreshToken { User = user, TokenHash = refresh.TokenHash, ExpiresAt = refresh.ExpiresAt };
        await _uow.RefreshTokens.AddAsync(entity, ct);
        await _uow.SaveChangesAsync(ct);   // gives the user and the token their ids

        if (replaces is not null)
        {
            replaces.ReplacedById = entity.Id;
            await _uow.SaveChangesAsync(ct);
        }

        var access = _tokens.CreateAccessToken(user, roleName);

        return new AuthResponseDto
        {
            AccessToken = access.Token,
            AccessTokenExpiresAt = access.ExpiresAt,
            RefreshToken = refresh.Token,
            RefreshTokenExpiresAt = refresh.ExpiresAt,
            User = new UserDto
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email,
                IsActive = user.IsActive,
                RoleId = user.RoleId,
                RoleName = roleName,
                CreatedAt = user.CreatedAt
            }
        };
    }

    private async Task RevokeAllAsync(int userId, DateTime now, CancellationToken ct)
    {
        var active = await _uow.RefreshTokens.QueryTracked()
            .Where(t => t.UserId == userId && t.RevokedAt == null)
            .ToListAsync(ct);
        active.ForEach(t => t.RevokedAt = now);
    }
}
