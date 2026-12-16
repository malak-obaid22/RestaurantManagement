using System.Globalization;
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using RestaurantManagement.Core.Constants;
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

public class OrderService : CrudServiceBase<Order, OrderDto, CreateOrderDto, UpdateOrderDto, OrderQuery>, IOrderService
{
    // Which status can follow which. Paid is only set by taking a payment.
    private static readonly Dictionary<OrderStatus, OrderStatus[]> AllowedMoves = new()
    {
        [OrderStatus.Pending] = new[] { OrderStatus.Preparing, OrderStatus.Cancelled },
        [OrderStatus.Preparing] = new[] { OrderStatus.Ready, OrderStatus.Cancelled },
        [OrderStatus.Ready] = new[] { OrderStatus.Served },
        [OrderStatus.Served] = Array.Empty<OrderStatus>(),
        [OrderStatus.Paid] = Array.Empty<OrderStatus>(),
        [OrderStatus.Cancelled] = Array.Empty<OrderStatus>()
    };

    private readonly ICurrentUserService _currentUser;
    private readonly RestaurantSettings _settings;
    private readonly ILogger<OrderService> _logger;

    public OrderService(IUnitOfWork uow, ICurrentUserService currentUser,
        IOptions<RestaurantSettings> settings, ILogger<OrderService> logger) : base(uow)
    {
        _currentUser = currentUser;
        _settings = settings.Value;
        _logger = logger;
    }

    protected override IGenericRepository<Order> Repository => Uow.Orders;
    protected override string EntityName => "Order";
    protected override Expression<Func<Order, OrderDto>> Projection => Projections.Order;
    protected override Expression<Func<Order, object>> DefaultSort => o => o.CreatedAt;

    protected override IReadOnlyDictionary<string, Expression<Func<Order, object>>> SortFields { get; } =
        new Dictionary<string, Expression<Func<Order, object>>>
        {
            ["id"] = o => o.Id,
            ["orderNumber"] = o => o.OrderNumber,
            ["createdAt"] = o => o.CreatedAt,
            ["total"] = o => o.Total,
            ["status"] = o => o.Status
        };

    protected override IQueryable<Order> ApplySearch(IQueryable<Order> q, string term) =>
        q.Where(o => o.OrderNumber.Contains(term)
                  || (o.Customer != null && (o.Customer.FullName.Contains(term) || o.Customer.Phone.Contains(term)))
                  || (o.Notes != null && o.Notes.Contains(term)));

    protected override IQueryable<Order> ApplyFilters(IQueryable<Order> q, OrderQuery f)
    {
        if (f.Status.HasValue) q = q.Where(o => o.Status == f.Status);
        if (f.Type.HasValue) q = q.Where(o => o.Type == f.Type);
        if (f.CustomerId.HasValue) q = q.Where(o => o.CustomerId == f.CustomerId);
        if (f.DiningTableId.HasValue) q = q.Where(o => o.DiningTableId == f.DiningTableId);
        if (f.From.HasValue) q = q.Where(o => o.CreatedAt >= f.From);
        if (f.To.HasValue) q = q.Where(o => o.CreatedAt <= f.To);
        if (f.MinTotal.HasValue) q = q.Where(o => o.Total >= f.MinTotal);
        if (f.MaxTotal.HasValue) q = q.Where(o => o.Total <= f.MaxTotal);
        return q;
    }

    protected override Task<Order?> LoadForChangeAsync(int id, CancellationToken ct) =>
        Uow.Orders.GetWithItemsAsync(id, ct);

    protected override async Task<Order> BuildEntityAsync(CreateOrderDto dto, CancellationToken ct)
    {
        var userId = _currentUser.UserId ?? throw new UnauthorizedException("Login required.");

        var order = new Order { CreatedByUserId = userId, Status = OrderStatus.Pending };

        await ApplyHeaderAsync(order, dto, ct);
        await ReplaceItemsAsync(order, dto.Items, ct);

        // Taken last, so a rejected order does not use up a number.
        order.OrderNumber = await NextOrderNumberAsync(ct);
        return order;
    }

    protected override async Task ApplyUpdateAsync(Order order, UpdateOrderDto dto, CancellationToken ct)
    {
        if (order.Status != OrderStatus.Pending)
            throw new BadRequestException($"Only pending orders can be edited. This order is {order.Status}.");

        var oldTableId = order.DiningTableId;
        await ApplyHeaderAsync(order, dto, ct);
        await ReplaceItemsAsync(order, dto.Items, ct);
        order.UpdatedAt = DateTime.UtcNow;   // always update the order row so its rowversion is checked

        if (oldTableId != order.DiningTableId)
            await Uow.ReleaseTableIfIdleAsync(oldTableId, order.Id, ct);
    }

    public async Task<OrderDto> UpdateStatusAsync(int id, OrderStatus status, CancellationToken ct = default)
    {
        var order = await Uow.Orders.GetWithItemsAsync(id, ct) ?? throw new NotFoundException(EntityName, id);

        if (status == OrderStatus.Paid)
            throw new BadRequestException("An order becomes Paid when a payment is recorded (POST /api/payments).");

        if (_currentUser.IsInRole(AppRoles.Chef) && status is not (OrderStatus.Preparing or OrderStatus.Ready))
            throw new ForbiddenException("The kitchen can only move orders to Preparing or Ready.");

        if (!AllowedMoves[order.Status].Contains(status))
            throw new BadRequestException($"Cannot move an order from {order.Status} to {status}.",
                new[] { AllowedMoves[order.Status].Length == 0
                    ? $"{order.Status} is a final status here."
                    : $"Allowed next statuses: {string.Join(", ", AllowedMoves[order.Status])}" });

        order.Status = status;
        if (status == OrderStatus.Cancelled)
            await Uow.ReleaseTableIfIdleAsync(order.DiningTableId, order.Id, ct);

        await Uow.SaveChangesAsync(ct);
        _logger.LogInformation("Order {OrderNumber} moved to {Status} by user {UserId}", order.OrderNumber, status, _currentUser.UserId);
        return await GetByIdAsync(id, ct);
    }

    protected override async Task BeforeDeleteAsync(Order order, CancellationToken ct)
    {
        if (order.Payment is not null || order.Status is not (OrderStatus.Pending or OrderStatus.Cancelled))
            throw new ConflictException("Only pending or cancelled orders without a payment can be deleted.");

        await Uow.ReleaseTableIfIdleAsync(order.DiningTableId, order.Id, ct);
    }

    private async Task ApplyHeaderAsync(Order order, CreateOrderDto dto, CancellationToken ct)
    {
        if (dto.Type == OrderType.DineIn && dto.DiningTableId is null)
            throw new BadRequestException("Dine-in orders need a diningTableId.");

        if (dto.Type != OrderType.DineIn && dto.DiningTableId is not null)
            throw new BadRequestException("Only dine-in orders can have a table.");

        if (dto.CustomerId.HasValue && !await Uow.Customers.AnyAsync(c => c.Id == dto.CustomerId, ct))
            throw new BadRequestException($"Customer {dto.CustomerId} does not exist.");

        if (dto.DiningTableId.HasValue)
        {
            var table = await Uow.DiningTables.GetByIdAsync(dto.DiningTableId.Value, ct)
                ?? throw new BadRequestException($"Table {dto.DiningTableId} does not exist.");
            if (table.Status == TableStatus.OutOfService)
                throw new BadRequestException($"Table {table.Number} is out of service.");
            table.Status = TableStatus.Occupied;
        }

        order.Type = dto.Type;
        order.CustomerId = dto.CustomerId;
        order.DiningTableId = dto.DiningTableId;
        order.Notes = dto.Notes?.Trim();
    }

    /// <summary>Prices always come from the menu (never from the client) and are frozen on the order line.</summary>
    private async Task ReplaceItemsAsync(Order order, List<OrderLineDto> lines, CancellationToken ct)
    {
        if (lines.Count == 0)
            throw new BadRequestException("An order needs at least one item.");

        var ids = lines.Select(l => l.MenuItemId).Distinct().ToList();
        var menu = await Uow.MenuItems.Query()
            .Where(m => ids.Contains(m.Id))
            .Select(m => new { m.Id, m.Name, m.Price, m.IsAvailable })
            .ToDictionaryAsync(m => m.Id, ct);

        var errors = new List<string>();
        foreach (var id in ids)
        {
            if (!menu.TryGetValue(id, out var item)) errors.Add($"Menu item {id} was not found.");
            else if (!item.IsAvailable) errors.Add($"'{item.Name}' is not available right now.");
        }
        if (errors.Count > 0)
            throw new BadRequestException("Some items cannot be ordered.", errors);

        order.Items.Clear();
        foreach (var line in lines)
        {
            order.Items.Add(new OrderItem
            {
                MenuItemId = line.MenuItemId,
                Quantity = line.Quantity,
                UnitPrice = menu[line.MenuItemId].Price,
                Notes = line.Notes?.Trim()
            });
        }

        order.Subtotal = order.Items.Sum(i => i.UnitPrice * i.Quantity);
        order.Tax = Math.Round(order.Subtotal * _settings.TaxRate, 2, MidpointRounding.AwayFromZero);
        order.Total = order.Subtotal + order.Tax;
    }

    /// <summary>ORD-yyyyMMdd-NNNN, where NNNN comes from a database sequence (unique across all days).</summary>
    private async Task<string> NextOrderNumberAsync(CancellationToken ct)
    {
        var next = await Uow.Orders.NextOrderSequenceAsync(ct);
        return string.Create(CultureInfo.InvariantCulture, $"ORD-{DateTime.UtcNow:yyyyMMdd}-{next:D4}");
    }
}
