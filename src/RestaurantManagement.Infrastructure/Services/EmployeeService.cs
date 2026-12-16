using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using RestaurantManagement.Core.Constants;
using RestaurantManagement.Core.Dtos;
using RestaurantManagement.Core.Entities;
using RestaurantManagement.Core.Exceptions;
using RestaurantManagement.Core.Interfaces.Repositories;
using RestaurantManagement.Core.Interfaces.Services;
using RestaurantManagement.Infrastructure.Common;
using RestaurantManagement.Infrastructure.Mapping;

namespace RestaurantManagement.Infrastructure.Services;

public class EmployeeService
    : CrudServiceBase<Employee, EmployeeDto, CreateEmployeeDto, UpdateEmployeeDto, EmployeeQuery>, IEmployeeService
{
    public EmployeeService(IUnitOfWork uow) : base(uow) { }

    protected override IGenericRepository<Employee> Repository => Uow.Employees;
    protected override string EntityName => "Employee";
    protected override Expression<Func<Employee, EmployeeDto>> Projection => Projections.Employee;

    protected override IReadOnlyDictionary<string, Expression<Func<Employee, object>>> SortFields { get; } =
        new Dictionary<string, Expression<Func<Employee, object>>>
        {
            ["id"] = e => e.Id,
            ["fullName"] = e => e.User.FullName,
            ["position"] = e => e.Position,
            ["monthlySalary"] = e => e.MonthlySalary,
            ["hireDate"] = e => e.HireDate
        };

    protected override IQueryable<Employee> ApplySearch(IQueryable<Employee> q, string term) =>
        q.Where(e => e.User.FullName.Contains(term) || e.User.Email.Contains(term)
                  || e.Position.Contains(term) || e.Phone.Contains(term));

    protected override IQueryable<Employee> ApplyFilters(IQueryable<Employee> q, EmployeeQuery f)
    {
        if (!string.IsNullOrWhiteSpace(f.Position)) q = q.Where(e => e.Position == f.Position.Trim());
        if (f.RoleId.HasValue) q = q.Where(e => e.User.RoleId == f.RoleId);
        if (f.MinSalary.HasValue) q = q.Where(e => e.MonthlySalary >= f.MinSalary);
        if (f.MaxSalary.HasValue) q = q.Where(e => e.MonthlySalary <= f.MaxSalary);
        if (f.HiredFrom.HasValue) q = q.Where(e => e.HireDate >= f.HiredFrom);
        if (f.HiredTo.HasValue) q = q.Where(e => e.HireDate <= f.HiredTo);
        return q;
    }

    protected override async Task<Employee> BuildEntityAsync(CreateEmployeeDto dto, CancellationToken ct)
    {
        var user = await Uow.Users.Query()
            .Where(u => u.Id == dto.UserId)
            .Select(u => new { u.Id, RoleName = u.Role.Name })
            .FirstOrDefaultAsync(ct)
            ?? throw new BadRequestException($"User {dto.UserId} does not exist.");

        if (user.RoleName == AppRoles.Customer)
            throw new BadRequestException("A customer account cannot be an employee. Change the user's role first.");

        if (await Uow.Employees.AnyAsync(e => e.UserId == dto.UserId, ct))
            throw new ConflictException($"User {dto.UserId} already has an employee record.");

        return new Employee
        {
            UserId = dto.UserId,
            Position = Normalize(dto.Position),
            Phone = Normalize(dto.Phone),
            MonthlySalary = dto.MonthlySalary,
            HireDate = dto.HireDate.Date
        };
    }

    protected override Task ApplyUpdateAsync(Employee employee, UpdateEmployeeDto dto, CancellationToken ct)
    {
        employee.Position = Normalize(dto.Position);
        employee.Phone = Normalize(dto.Phone);
        employee.MonthlySalary = dto.MonthlySalary;
        employee.HireDate = dto.HireDate.Date;
        return Task.CompletedTask;
    }
}
