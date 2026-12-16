using System.Linq.Expressions;
using RestaurantManagement.Core.Dtos;
using RestaurantManagement.Core.Entities;
using RestaurantManagement.Core.Exceptions;
using RestaurantManagement.Core.Interfaces.Repositories;
using RestaurantManagement.Core.Interfaces.Services;
using RestaurantManagement.Infrastructure.Common;
using RestaurantManagement.Infrastructure.Mapping;

namespace RestaurantManagement.Infrastructure.Services;

public class DiningTableService
    : CrudServiceBase<DiningTable, DiningTableDto, CreateDiningTableDto, UpdateDiningTableDto, DiningTableQuery>, IDiningTableService
{
    public DiningTableService(IUnitOfWork uow) : base(uow) { }

    protected override IGenericRepository<DiningTable> Repository => Uow.DiningTables;
    protected override string EntityName => "Table";
    protected override Expression<Func<DiningTable, DiningTableDto>> Projection => Projections.DiningTable;
    protected override Expression<Func<DiningTable, object>> DefaultSort => t => t.Number;

    protected override IReadOnlyDictionary<string, Expression<Func<DiningTable, object>>> SortFields { get; } =
        new Dictionary<string, Expression<Func<DiningTable, object>>>
        {
            ["id"] = t => t.Id,
            ["number"] = t => t.Number,
            ["seats"] = t => t.Seats,
            ["location"] = t => t.Location,
            ["status"] = t => t.Status
        };

    protected override IQueryable<DiningTable> ApplySearch(IQueryable<DiningTable> q, string term) =>
        int.TryParse(term, out var number)
            ? q.Where(t => t.Number == number || t.Location.Contains(term))
            : q.Where(t => t.Location.Contains(term));

    protected override IQueryable<DiningTable> ApplyFilters(IQueryable<DiningTable> q, DiningTableQuery f)
    {
        if (f.Status.HasValue) q = q.Where(t => t.Status == f.Status);
        if (f.MinSeats.HasValue) q = q.Where(t => t.Seats >= f.MinSeats);
        if (!string.IsNullOrWhiteSpace(f.Location)) q = q.Where(t => t.Location == f.Location.Trim());
        return q;
    }

    protected override async Task<DiningTable> BuildEntityAsync(CreateDiningTableDto dto, CancellationToken ct)
    {
        var table = new DiningTable();
        await MapAsync(table, dto, ct);
        return table;
    }

    protected override Task ApplyUpdateAsync(DiningTable table, UpdateDiningTableDto dto, CancellationToken ct) =>
        MapAsync(table, dto, ct);

    private async Task MapAsync(DiningTable table, CreateDiningTableDto dto, CancellationToken ct)
    {
        if (await Uow.DiningTables.AnyAsync(t => t.Number == dto.Number && t.Id != table.Id, ct))
            throw new ConflictException($"Table number {dto.Number} already exists.");

        table.Number = dto.Number;
        table.Seats = dto.Seats;
        table.Location = Normalize(dto.Location);
        table.Status = dto.Status;
    }

    protected override async Task BeforeDeleteAsync(DiningTable table, CancellationToken ct)
    {
        if (await Uow.Orders.AnyAsync(o => o.DiningTableId == table.Id, ct)
            || await Uow.Reservations.AnyAsync(r => r.DiningTableId == table.Id, ct))
            throw new ConflictException("This table has orders or reservations. Set its status to OutOfService instead.");
    }
}
