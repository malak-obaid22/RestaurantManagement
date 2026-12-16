using System.Linq.Expressions;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using RestaurantManagement.Core.Dtos;
using RestaurantManagement.Core.Entities;
using RestaurantManagement.Core.Enums;
using RestaurantManagement.Core.Exceptions;
using RestaurantManagement.Core.Interfaces.Repositories;
using RestaurantManagement.Core.Interfaces.Services;
using RestaurantManagement.Core.Settings;
using RestaurantManagement.Infrastructure.Common;
using RestaurantManagement.Infrastructure.Mapping;

namespace RestaurantManagement.Infrastructure.Services;

public class PaymentService
    : CrudServiceBase<Payment, PaymentDto, CreatePaymentDto, UpdatePaymentDto, PaymentQuery>, IPaymentService
{
    private readonly ICurrentUserService _currentUser;
    private readonly RestaurantSettings _settings;
    private readonly ILogger<PaymentService> _logger;

    public PaymentService(IUnitOfWork uow, ICurrentUserService currentUser,
        IOptions<RestaurantSettings> settings, ILogger<PaymentService> logger) : base(uow)
    {
        _currentUser = currentUser;
        _settings = settings.Value;
        _logger = logger;
    }

    protected override IGenericRepository<Payment> Repository => Uow.Payments;
    protected override string EntityName => "Payment";
    protected override Expression<Func<Payment, PaymentDto>> Projection => Projections.Payment;
    protected override Expression<Func<Payment, object>> DefaultSort => p => p.PaidAt;

    protected override IReadOnlyDictionary<string, Expression<Func<Payment, object>>> SortFields { get; } =
        new Dictionary<string, Expression<Func<Payment, object>>>
        {
            ["id"] = p => p.Id,
            ["paidAt"] = p => p.PaidAt,
            ["amount"] = p => p.Amount,
            ["method"] = p => p.Method,
            ["orderNumber"] = p => p.Order.OrderNumber
        };

    protected override IQueryable<Payment> ApplySearch(IQueryable<Payment> q, string term) =>
        q.Where(p => p.Order.OrderNumber.Contains(term) || (p.Reference != null && p.Reference.Contains(term)));

    protected override IQueryable<Payment> ApplyFilters(IQueryable<Payment> q, PaymentQuery f)
    {
        if (f.Method.HasValue) q = q.Where(p => p.Method == f.Method);
        if (f.OrderId.HasValue) q = q.Where(p => p.OrderId == f.OrderId);
        if (f.From.HasValue) q = q.Where(p => p.PaidAt >= f.From);
        if (f.To.HasValue) q = q.Where(p => p.PaidAt <= f.To);
        if (f.MinAmount.HasValue) q = q.Where(p => p.Amount >= f.MinAmount);
        if (f.MaxAmount.HasValue) q = q.Where(p => p.Amount <= f.MaxAmount);
        return q;
    }

    protected override async Task<Payment> BuildEntityAsync(CreatePaymentDto dto, CancellationToken ct)
    {
        var userId = _currentUser.UserId ?? throw new UnauthorizedException("Login required.");

        var order = await Uow.Orders.GetWithItemsAsync(dto.OrderId, ct)
            ?? throw new BadRequestException($"Order {dto.OrderId} does not exist.");

        if (order.Payment is not null || order.Status == OrderStatus.Paid)
            throw new ConflictException($"Order {order.OrderNumber} is already paid.");

        if (order.Status == OrderStatus.Cancelled)
            throw new BadRequestException("A cancelled order cannot be paid.");

        var payable = order.Type == OrderType.DineIn
            ? order.Status == OrderStatus.Served
            : order.Status is OrderStatus.Ready or OrderStatus.Served;
        if (!payable)
            throw new BadRequestException(order.Type == OrderType.DineIn
                ? "Dine-in orders are paid after they are served."
                : "Takeaway and delivery orders are paid when they are ready.");

        if (dto.Amount < order.Total)
            throw new BadRequestException($"Amount {dto.Amount:0.00} is less than the order total {order.Total:0.00}.");

        order.Status = OrderStatus.Paid;
        order.UpdatedAt = DateTime.UtcNow;
        await Uow.ReleaseTableIfIdleAsync(order.DiningTableId, order.Id, ct);
        var points = await ChangeLoyaltyPointsAsync(order.CustomerId, PointsFor(order.Total), ct);

        _logger.LogInformation("Payment of {Amount} for order {OrderNumber} by user {UserId}", dto.Amount, order.OrderNumber, userId);

        return new Payment
        {
            OrderId = order.Id,
            Amount = dto.Amount,
            Method = dto.Method,
            Reference = dto.Reference?.Trim(),
            PaidAt = DateTime.UtcNow,
            ReceivedByUserId = userId,
            PointsAwarded = points
        };
    }

    protected override Task ApplyUpdateAsync(Payment payment, UpdatePaymentDto dto, CancellationToken ct)
    {
        // Amount and order are fixed once recorded; refund (delete) and pay again to change them.
        payment.Method = dto.Method;
        payment.Reference = dto.Reference?.Trim();
        return Task.CompletedTask;
    }

    /// <summary>Deleting a payment is a refund: the order goes back to Served and the points are taken back.</summary>
    protected override async Task BeforeDeleteAsync(Payment payment, CancellationToken ct)
    {
        var order = await Uow.Orders.GetWithItemsAsync(payment.OrderId, ct)
            ?? throw new NotFoundException("Order", payment.OrderId);

        order.Status = OrderStatus.Served;
        order.UpdatedAt = DateTime.UtcNow;
        await ChangeLoyaltyPointsAsync(order.CustomerId, -payment.PointsAwarded, ct);

        // The order is open again, so a dine-in table is busy again.
        if (order.DiningTableId is not null)
        {
            var table = await Uow.DiningTables.GetByIdAsync(order.DiningTableId.Value, ct);
            if (table is { Status: TableStatus.Available })
                table.Status = TableStatus.Occupied;
        }
        _logger.LogWarning("Payment {PaymentId} for order {OrderNumber} was refunded by user {UserId}",
            payment.Id, order.OrderNumber, _currentUser.UserId);
    }

    private int PointsFor(decimal total) =>
        (int)Math.Min(int.MaxValue, Math.Floor(total) * _settings.LoyaltyPointsPerCurrencyUnit);

    /// <summary>Adds (or with a negative value removes) points. Returns how many were actually added.</summary>
    private async Task<int> ChangeLoyaltyPointsAsync(int? customerId, int points, CancellationToken ct)
    {
        if (customerId is null || points == 0) return 0;
        var customer = await Uow.Customers.GetByIdAsync(customerId.Value, ct);
        if (customer is null) return 0;

        var before = customer.LoyaltyPoints;
        customer.LoyaltyPoints = (int)Math.Clamp((long)before + points, 0, int.MaxValue);   // long: no overflow
        return customer.LoyaltyPoints - before;
    }
}
