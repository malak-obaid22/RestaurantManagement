using System.Linq.Expressions;
using RestaurantManagement.Core.Dtos;
using RestaurantManagement.Core.Entities;
using RestaurantManagement.Core.Exceptions;
using RestaurantManagement.Core.Interfaces.Repositories;
using RestaurantManagement.Core.Interfaces.Services;
using RestaurantManagement.Infrastructure.Common;
using RestaurantManagement.Infrastructure.Mapping;

namespace RestaurantManagement.Infrastructure.Services;

public class RoleService : CrudServiceBase<Role, RoleDto, CreateRoleDto, UpdateRoleDto, RoleQuery>, IRoleService
{
    public RoleService(IUnitOfWork uow) : base(uow) { }

    protected override IGenericRepository<Role> Repository => Uow.Roles;
    protected override string EntityName => "Role";
    protected override Expression<Func<Role, RoleDto>> Projection => Projections.Role;

    protected override IReadOnlyDictionary<string, Expression<Func<Role, object>>> SortFields { get; } =
        new Dictionary<string, Expression<Func<Role, object>>>
        {
            ["id"] = r => r.Id,
            ["name"] = r => r.Name,
            ["userCount"] = r => r.Users.Count,
            ["createdAt"] = r => r.CreatedAt
        };

    protected override IQueryable<Role> ApplySearch(IQueryable<Role> q, string term) =>
        q.Where(r => r.Name.Contains(term) || (r.Description != null && r.Description.Contains(term)));

    protected override IQueryable<Role> ApplyFilters(IQueryable<Role> q, RoleQuery f) =>
        f.IsSystem.HasValue ? q.Where(r => r.IsSystem == f.IsSystem) : q;

    protected override async Task<Role> BuildEntityAsync(CreateRoleDto dto, CancellationToken ct)
    {
        var name = Normalize(dto.Name);
        if (await Uow.Roles.AnyAsync(r => r.Name == name, ct))
            throw new ConflictException($"A role named '{name}' already exists.");

        return new Role { Name = name, Description = dto.Description?.Trim(), IsSystem = false };
    }

    protected override async Task ApplyUpdateAsync(Role role, UpdateRoleDto dto, CancellationToken ct)
    {
        var name = Normalize(dto.Name);
        if (role.IsSystem && !string.Equals(role.Name, name, StringComparison.Ordinal))
            throw new BadRequestException("Built-in roles cannot be renamed because the API uses their names for authorization.");

        if (await Uow.Roles.AnyAsync(r => r.Name == name && r.Id != role.Id, ct))
            throw new ConflictException($"A role named '{name}' already exists.");

        role.Name = name;
        role.Description = dto.Description?.Trim();
    }

    protected override async Task BeforeDeleteAsync(Role role, CancellationToken ct)
    {
        if (role.IsSystem)
            throw new BadRequestException("Built-in roles cannot be deleted.");

        if (await Uow.Users.AnyAsync(u => u.RoleId == role.Id, ct))
            throw new ConflictException("This role still has users. Move them to another role first.");
    }
}
