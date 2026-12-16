using System.Linq.Expressions;
using RestaurantManagement.Core.Dtos;
using RestaurantManagement.Core.Entities;
using RestaurantManagement.Core.Exceptions;
using RestaurantManagement.Core.Interfaces.Repositories;
using RestaurantManagement.Core.Interfaces.Services;
using RestaurantManagement.Infrastructure.Common;
using RestaurantManagement.Infrastructure.Mapping;

namespace RestaurantManagement.Infrastructure.Services;

public class CustomerService
    : CrudServiceBase<Customer, CustomerDto, CreateCustomerDto, UpdateCustomerDto, CustomerQuery>, ICustomerService
{
    public CustomerService(IUnitOfWork uow) : base(uow) { }

    protected override IGenericRepository<Customer> Repository => Uow.Customers;
    protected override string EntityName => "Customer";
    protected override Expression<Func<Customer, CustomerDto>> Projection => Projections.Customer;

    protected override IReadOnlyDictionary<string, Expression<Func<Customer, object>>> SortFields { get; } =
        new Dictionary<string, Expression<Func<Customer, object>>>
        {
            ["id"] = c => c.Id,
            ["fullName"] = c => c.FullName,
            ["loyaltyPoints"] = c => c.LoyaltyPoints,
            ["orderCount"] = c => c.Orders.Count,
            ["createdAt"] = c => c.CreatedAt
        };

    protected override IQueryable<Customer> ApplySearch(IQueryable<Customer> q, string term) =>
        q.Where(c => c.FullName.Contains(term) || c.Phone.Contains(term)
                  || (c.Email != null && c.Email.Contains(term)));

    protected override IQueryable<Customer> ApplyFilters(IQueryable<Customer> q, CustomerQuery f)
    {
        if (f.MinLoyaltyPoints.HasValue) q = q.Where(c => c.LoyaltyPoints >= f.MinLoyaltyPoints);
        if (f.HasAccount == true) q = q.Where(c => c.UserId != null);
        if (f.HasAccount == false) q = q.Where(c => c.UserId == null);
        return q;
    }

    protected override async Task<Customer> BuildEntityAsync(CreateCustomerDto dto, CancellationToken ct)
    {
        var customer = new Customer();
        await MapAsync(customer, dto, ct);
        return customer;
    }

    protected override async Task ApplyUpdateAsync(Customer customer, UpdateCustomerDto dto, CancellationToken ct)
    {
        await MapAsync(customer, dto, ct);
        customer.LoyaltyPoints = dto.LoyaltyPoints;
    }

    private async Task MapAsync(Customer customer, CreateCustomerDto dto, CancellationToken ct)
    {
        var phone = Normalize(dto.Phone);
        if (await Uow.Customers.AnyAsync(c => c.Phone == phone && c.Id != customer.Id, ct))
            throw new ConflictException($"Another customer already uses phone {phone}.");

        customer.FullName = Normalize(dto.FullName);
        customer.Phone = phone;
        customer.Email = dto.Email is null ? null : NormalizeEmail(dto.Email);
    }

    protected override async Task BeforeDeleteAsync(Customer customer, CancellationToken ct)
    {
        if (await Uow.Orders.AnyAsync(o => o.CustomerId == customer.Id, ct)
            || await Uow.Reservations.AnyAsync(r => r.CustomerId == customer.Id, ct))
            throw new ConflictException("This customer has orders or reservations and cannot be deleted.");
    }
}
