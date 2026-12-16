using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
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

public class ReservationService
    : CrudServiceBase<Reservation, ReservationDto, CreateReservationDto, UpdateReservationDto, ReservationQuery>, IReservationService
{
    private readonly ICurrentUserService _currentUser;
    private readonly RestaurantSettings _settings;

    public ReservationService(IUnitOfWork uow, ICurrentUserService currentUser, IOptions<RestaurantSettings> settings) : base(uow)
    {
        _currentUser = currentUser;
        _settings = settings.Value;
    }

    protected override IGenericRepository<Reservation> Repository => Uow.Reservations;
    protected override string EntityName => "Reservation";
    protected override Expression<Func<Reservation, ReservationDto>> Projection => Projections.Reservation;
    protected override Expression<Func<Reservation, object>> DefaultSort => r => r.ReservedFor;

    protected override IReadOnlyDictionary<string, Expression<Func<Reservation, object>>> SortFields { get; } =
        new Dictionary<string, Expression<Func<Reservation, object>>>
        {
            ["id"] = r => r.Id,
            ["reservedFor"] = r => r.ReservedFor,
            ["partySize"] = r => r.PartySize,
            ["status"] = r => r.Status,
            ["customer"] = r => r.Customer.FullName,
            ["tableNumber"] = r => r.DiningTable.Number
        };

    private bool IsCustomer => _currentUser.IsInRole(AppRoles.Customer);

    /// <summary>A logged-in customer only ever sees their own reservations.</summary>
    protected override IQueryable<Reservation> ApplyScope(IQueryable<Reservation> q)
    {
        if (!IsCustomer) return q;
        var userId = _currentUser.UserId;
        return q.Where(r => r.Customer.UserId == userId);
    }

    protected override IQueryable<Reservation> ApplySearch(IQueryable<Reservation> q, string term) =>
        q.Where(r => r.Customer.FullName.Contains(term) || r.Customer.Phone.Contains(term)
                  || (r.Notes != null && r.Notes.Contains(term)));

    protected override IQueryable<Reservation> ApplyFilters(IQueryable<Reservation> q, ReservationQuery f)
    {
        if (f.Status.HasValue) q = q.Where(r => r.Status == f.Status);
        if (f.CustomerId.HasValue) q = q.Where(r => r.CustomerId == f.CustomerId);
        if (f.DiningTableId.HasValue) q = q.Where(r => r.DiningTableId == f.DiningTableId);
        if (f.From.HasValue) q = q.Where(r => r.ReservedFor >= f.From);
        if (f.To.HasValue) q = q.Where(r => r.ReservedFor <= f.To);
        return q;
    }

    protected override async Task<Reservation> BuildEntityAsync(CreateReservationDto dto, CancellationToken ct)
    {
        int customerId;
        if (IsCustomer)
        {
            var userId = _currentUser.UserId;
            customerId = await Uow.Customers.Query().Where(c => c.UserId == userId).Select(c => c.Id).FirstOrDefaultAsync(ct);
            if (customerId == 0)
                throw new BadRequestException("Your account has no customer profile.");
        }
        else
        {
            if (dto.CustomerId is null)
                throw new BadRequestException("customerId is required when staff create a reservation.");
            if (!await Uow.Customers.AnyAsync(c => c.Id == dto.CustomerId, ct))
                throw new BadRequestException($"Customer {dto.CustomerId} does not exist.");
            customerId = dto.CustomerId.Value;
        }

        var when = AsUtc(dto.ReservedFor);
        if (when <= DateTime.UtcNow)
            throw new BadRequestException("A reservation must be in the future.");

        await ValidateTableSlotAsync(dto.DiningTableId, when, dto.PartySize, null, ct);

        return new Reservation
        {
            CustomerId = customerId,
            DiningTableId = dto.DiningTableId,
            ReservedFor = when,
            PartySize = dto.PartySize,
            Notes = dto.Notes?.Trim(),
            Status = ReservationStatus.Pending
        };
    }

    protected override async Task ApplyUpdateAsync(Reservation r, UpdateReservationDto dto, CancellationToken ct)
    {
        if (IsCustomer)
        {
            if (r.Status is not (ReservationStatus.Pending or ReservationStatus.Confirmed))
                throw new BadRequestException("Only pending or confirmed reservations can be changed.");
            if (dto.Status is not (ReservationStatus.Pending or ReservationStatus.Confirmed or ReservationStatus.Cancelled))
                throw new ForbiddenException("Customers can only keep or cancel their reservation.");
            if (dto.Status == ReservationStatus.Confirmed && r.Status != ReservationStatus.Confirmed)
                throw new ForbiddenException("Only staff can confirm a reservation.");
        }

        var when = AsUtc(dto.ReservedFor);
        var slotChanged = when != r.ReservedFor || dto.DiningTableId != r.DiningTableId || dto.PartySize != r.PartySize;
        var wasActive = IsActive(r.Status);
        var willBeActive = IsActive(dto.Status);

        // Check again whenever the booking changes or comes back to life (for example Cancelled -> Confirmed),
        // so a restored booking cannot overlap one made in the meantime or sit in the past.
        if (willBeActive && (slotChanged || !wasActive))
        {
            if ((when != r.ReservedFor || !wasActive) && when <= DateTime.UtcNow)
                throw new BadRequestException("A reservation must be in the future.");
            await ValidateTableSlotAsync(dto.DiningTableId, when, dto.PartySize, r.Id, ct);
        }

        r.DiningTableId = dto.DiningTableId;
        r.ReservedFor = when;
        r.PartySize = dto.PartySize;
        r.Status = dto.Status;
        r.Notes = dto.Notes?.Trim();
    }

    private async Task ValidateTableSlotAsync(int tableId, DateTime when, int partySize, int? excludeId, CancellationToken ct)
    {
        var table = await Uow.DiningTables.Query().FirstOrDefaultAsync(t => t.Id == tableId, ct)
            ?? throw new BadRequestException($"Table {tableId} does not exist.");

        if (table.Status == TableStatus.OutOfService)
            throw new BadRequestException($"Table {table.Number} is out of service.");

        if (partySize > table.Seats)
            throw new BadRequestException($"Table {table.Number} has {table.Seats} seats, the party has {partySize} people.");

        var slot = TimeSpan.FromMinutes(_settings.ReservationSlotMinutes);
        var start = when - slot;
        var end = when + slot;
        var exclude = excludeId ?? 0;

        var clash = await Uow.Reservations.AnyAsync(r =>
            r.DiningTableId == tableId && r.Id != exclude &&
            (r.Status == ReservationStatus.Pending || r.Status == ReservationStatus.Confirmed || r.Status == ReservationStatus.Seated) &&
            r.ReservedFor > start && r.ReservedFor < end, ct);

        if (clash)
            throw new ConflictException($"Table {table.Number} is already booked within {_settings.ReservationSlotMinutes} minutes of that time.");
    }

    private static bool IsActive(ReservationStatus status) =>
        status is ReservationStatus.Pending or ReservationStatus.Confirmed or ReservationStatus.Seated;

    /// <summary>The API works in UTC. A time sent without a zone is taken as UTC.</summary>
    private static DateTime AsUtc(DateTime value) => value.Kind switch
    {
        DateTimeKind.Utc => value,
        DateTimeKind.Local => value.ToUniversalTime(),
        _ => DateTime.SpecifyKind(value, DateTimeKind.Utc)
    };
}
