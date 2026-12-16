using RestaurantManagement.Core.Enums;
using RestaurantManagement.Core.Interfaces.Repositories;

namespace RestaurantManagement.Infrastructure.Common;

public static class TableHelper
{
    /// <summary>Marks a table Available again when it has no other open (not paid, not cancelled) order.</summary>
    public static async Task ReleaseTableIfIdleAsync(this IUnitOfWork uow, int? tableId, int finishedOrderId, CancellationToken ct)
    {
        if (tableId is null) return;

        var stillBusy = await uow.Orders.AnyAsync(o =>
            o.DiningTableId == tableId && o.Id != finishedOrderId &&
            o.Status != OrderStatus.Paid && o.Status != OrderStatus.Cancelled, ct);

        if (stillBusy) return;

        var table = await uow.DiningTables.GetByIdAsync(tableId.Value, ct);
        if (table is { Status: TableStatus.Occupied })
            table.Status = TableStatus.Available;
    }
}
