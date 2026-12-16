using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using RestaurantManagement.Core.Dtos;
using RestaurantManagement.Core.Entities;
using RestaurantManagement.Core.Exceptions;
using RestaurantManagement.Core.Interfaces.Repositories;
using RestaurantManagement.Core.Interfaces.Services;
using RestaurantManagement.Infrastructure.Common;
using RestaurantManagement.Infrastructure.Mapping;

namespace RestaurantManagement.Infrastructure.Services;

public class UserService : CrudServiceBase<User, UserDto, CreateUserDto, UpdateUserDto, UserQuery>, IUserService
{
    private readonly IPasswordHasherService _hasher;
    private readonly ICurrentUserService _currentUser;

    public UserService(IUnitOfWork uow, IPasswordHasherService hasher, ICurrentUserService currentUser) : base(uow)
    {
        _hasher = hasher;
        _currentUser = currentUser;
    }

    protected override IGenericRepository<User> Repository => Uow.Users;
    protected override string EntityName => "User";
    protected override Expression<Func<User, UserDto>> Projection => Projections.User;

    protected override IReadOnlyDictionary<string, Expression<Func<User, object>>> SortFields { get; } =
        new Dictionary<string, Expression<Func<User, object>>>
        {
            ["id"] = u => u.Id,
            ["fullName"] = u => u.FullName,
            ["email"] = u => u.Email,
            ["role"] = u => u.Role.Name,
            ["createdAt"] = u => u.CreatedAt
        };

    protected override IQueryable<User> ApplySearch(IQueryable<User> q, string term) =>
        q.Where(u => u.FullName.Contains(term) || u.Email.Contains(term));

    protected override IQueryable<User> ApplyFilters(IQueryable<User> q, UserQuery f)
    {
        if (f.RoleId.HasValue) q = q.Where(u => u.RoleId == f.RoleId);
        if (f.IsActive.HasValue) q = q.Where(u => u.IsActive == f.IsActive);
        return q;
    }

    protected override async Task<User> BuildEntityAsync(CreateUserDto dto, CancellationToken ct)
    {
        var email = NormalizeEmail(dto.Email);
        await EnsureEmailFreeAsync(email, null, ct);
        await EnsureRoleExistsAsync(dto.RoleId, ct);

        return new User
        {
            FullName = Normalize(dto.FullName),
            Email = email,
            PasswordHash = _hasher.Hash(dto.Password),
            RoleId = dto.RoleId,
            IsActive = dto.IsActive
        };
    }

    protected override async Task ApplyUpdateAsync(User user, UpdateUserDto dto, CancellationToken ct)
    {
        var email = NormalizeEmail(dto.Email);
        await EnsureEmailFreeAsync(email, user.Id, ct);
        await EnsureRoleExistsAsync(dto.RoleId, ct);

        // Stop an admin from locking themselves out by mistake.
        if (user.Id == _currentUser.UserId && (dto.RoleId != user.RoleId || !dto.IsActive))
            throw new BadRequestException("You cannot change your own role or deactivate your own account.");

        var mustRevokeSessions = !dto.IsActive || !string.IsNullOrEmpty(dto.NewPassword) || dto.RoleId != user.RoleId;

        user.FullName = Normalize(dto.FullName);
        user.Email = email;
        user.RoleId = dto.RoleId;
        user.IsActive = dto.IsActive;
        if (!string.IsNullOrEmpty(dto.NewPassword))
            user.PasswordHash = _hasher.Hash(dto.NewPassword);

        if (mustRevokeSessions)
        {
            var now = DateTime.UtcNow;
            var tokens = await Uow.RefreshTokens.QueryTracked()
                .Where(t => t.UserId == user.Id && t.RevokedAt == null)
                .ToListAsync(ct);
            tokens.ForEach(t => t.RevokedAt = now);
        }
    }

    protected override async Task BeforeDeleteAsync(User user, CancellationToken ct)
    {
        if (user.Id == _currentUser.UserId)
            throw new BadRequestException("You cannot delete your own account.");

        if (await Uow.Orders.AnyAsync(o => o.CreatedByUserId == user.Id, ct)
            || await Uow.Payments.AnyAsync(p => p.ReceivedByUserId == user.Id, ct))
            throw new ConflictException("This user has orders or payments on record. Deactivate the account instead (isActive = false).");
    }

    private async Task EnsureEmailFreeAsync(string email, int? exceptId, CancellationToken ct)
    {
        if (await Uow.Users.AnyAsync(u => u.Email == email && u.Id != (exceptId ?? 0), ct))
            throw new ConflictException($"The email '{email}' is already registered.");
    }

    private async Task EnsureRoleExistsAsync(int roleId, CancellationToken ct)
    {
        if (!await Uow.Roles.AnyAsync(r => r.Id == roleId, ct))
            throw new BadRequestException($"Role {roleId} does not exist.");
    }
}
