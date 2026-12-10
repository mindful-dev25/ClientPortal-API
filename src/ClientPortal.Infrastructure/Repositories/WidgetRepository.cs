using System.Globalization;
using ClientPortal.Application.Widgets;
using ClientPortal.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace ClientPortal.Infrastructure.Repositories;

/// <summary>
/// Widget views through EF Core. Every query filters by client. Text dates ("MM/dd/yyyy" in the views)
/// become <see cref="DateOnly"/> here; a malformed date fails the request, as it did in v1.
/// </summary>
internal sealed class WidgetRepository(WidgetViewsDbContext db) : IWidgetRepository
{
    private const string ViewDateFormat = "MM/dd/yyyy";

    public async Task<IReadOnlyList<StatusCount>> GetOrderStatusCountsAsync(int clientId, DateOnly orderDate, CancellationToken cancellationToken)
    {
        var date = FormatViewDate(orderDate);
        return await db.OrderCountByStatus.AsNoTracking()
            .Where(v => v.ClientId == clientId && v.OrderDate == date)
            .OrderByDescending(v => v.OrderCount)
            .Select(v => new StatusCount(v.OrderStatus, v.OrderCount))
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<DailyChannelCount>> GetShippedOrdersAsync(int clientId, CancellationToken cancellationToken)
    {
        // Ordered by the text column, as v1 did (month first, so not strictly by date across years).
        var rows = await db.OrderShippedCountByChannel.AsNoTracking()
            .Where(v => v.ClientId == clientId)
            .OrderByDescending(v => v.ShipDate)
            .Select(v => new { v.ShipDate, v.Channel, v.Total })
            .ToListAsync(cancellationToken);

        return rows.Select(r => new DailyChannelCount(ParseViewDate(r.ShipDate), r.Channel, r.Total)).ToList();
    }

    public async Task<IReadOnlyList<DailyChannelCount>> GetOrdersByChannelAsync(int clientId, CancellationToken cancellationToken)
    {
        var rows = await db.OrderCountByChannel.AsNoTracking()
            .Where(v => v.ClientId == clientId)
            .OrderByDescending(v => v.OrderCount)
            .Select(v => new { v.OrderDate, v.OrderChannel, v.OrderCount })
            .ToListAsync(cancellationToken);

        return rows.Select(r => new DailyChannelCount(ParseViewDate(r.OrderDate), r.OrderChannel, r.OrderCount)).ToList();
    }

    public async Task<IReadOnlyList<ItemSales>> GetTopSellingItemsAsync(int clientId, int top, CancellationToken cancellationToken) =>
        await db.InventoryQtySold.AsNoTracking()
            .Where(v => v.ClientId == clientId)
            .OrderByDescending(v => v.InventoryCount)
            .Take(top)
            .Select(v => new ItemSales(v.InventoryNum, v.InventoryCount))
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<DailyShipMethodCount>> GetOrdersByShipMethodAsync(int clientId, CancellationToken cancellationToken)
    {
        var rows = await db.SalesOrdersByShipMethod.AsNoTracking()
            .Where(v => v.ClientId == clientId)
            .OrderByDescending(v => v.Total)
            .Select(v => new { v.Date, v.Method, v.Total })
            .ToListAsync(cancellationToken);

        return rows.Select(r => new DailyShipMethodCount(DateOnly.FromDateTime(r.Date), r.Method ?? string.Empty, r.Total)).ToList();
    }

    public Task<PromisesMetRow?> GetPromisesMetAsync(int clientId, CancellationToken cancellationToken) =>
        db.PromisesMet.AsNoTracking()
            .Where(v => v.ClientId == clientId)
            .Select(v => new PromisesMetRow(v.OnTimePercent, v.FulfilmentAccuracyPercent, v.FulfilmentSavings))
            .FirstOrDefaultAsync(cancellationToken);

    public async Task<IReadOnlyList<StatusCount>> GetAsnStatusCountsAsync(int clientId, CancellationToken cancellationToken) =>
        await db.AsnCountByStatus.AsNoTracking()
            .Where(v => v.ClientId == clientId)
            .Select(v => new StatusCount(v.AsnStatus, v.AsnCount))
            .ToListAsync(cancellationToken);

    public Task<ReceivesRow?> GetReceivesAsync(int clientId, CancellationToken cancellationToken) =>
        db.Receives.AsNoTracking()
            .Where(v => v.ClientId == clientId)
            .Select(v => new ReceivesRow(v.Total, v.Nonconforming))
            .FirstOrDefaultAsync(cancellationToken);

    public async Task<IReadOnlyList<StatusCount>> GetInventoryStatusCountsAsync(int clientId, CancellationToken cancellationToken) =>
        await db.InventoryCountByStatus.AsNoTracking()
            .Where(v => v.ClientId == clientId)
            .Select(v => new StatusCount(v.InventoryStatus, v.InventoryCount))
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<DailyChannelCount>> GetReturnedOrdersAsync(int clientId, CancellationToken cancellationToken)
    {
        var rows = await db.ReturnedOrders.AsNoTracking()
            .Where(v => v.ClientId == clientId)
            .Select(v => new { v.Date, v.Channel, v.Total })
            .ToListAsync(cancellationToken);

        return rows.Select(r => new DailyChannelCount(DateOnly.FromDateTime(r.Date), r.Channel, r.Total)).ToList();
    }

    public async Task<IReadOnlyList<DailyChannelCount>> GetReturnedUnitsAsync(int clientId, CancellationToken cancellationToken)
    {
        var rows = await db.ReturnedUnits.AsNoTracking()
            .Where(v => v.ClientId == clientId)
            .Select(v => new { v.Date, v.Channel, v.Total })
            .ToListAsync(cancellationToken);

        return rows.Select(r => new DailyChannelCount(DateOnly.FromDateTime(r.Date), r.Channel, r.Total)).ToList();
    }

    public Task<int?> GetAverageReturnsAsync(int clientId, CancellationToken cancellationToken) =>
        db.AverageReturns.AsNoTracking().Where(v => v.ClientId == clientId).Select(v => (int?)v.Total).FirstOrDefaultAsync(cancellationToken);

    public Task<int?> GetAverageUnitsReturnedAsync(int clientId, CancellationToken cancellationToken) =>
        db.AverageUnitsReturned.AsNoTracking().Where(v => v.ClientId == clientId).Select(v => (int?)v.Total).FirstOrDefaultAsync(cancellationToken);

    public async Task<IReadOnlyList<TopReturnedItemRow>> GetTopReturnedItemsAsync(int clientId, CancellationToken cancellationToken) =>
        await db.TopReturnedItems.AsNoTracking()
            .Where(v => v.ClientId == clientId)
            .Select(v => new TopReturnedItemRow(v.ProductId, v.ReturnQuantity, v.ReturnRank, v.Sku, v.Name))
            .ToListAsync(cancellationToken);

    internal static string FormatViewDate(DateOnly date) => date.ToString(ViewDateFormat, CultureInfo.InvariantCulture);

    /// <summary>Throws on a missing or malformed date, as v1 did.</summary>
    internal static DateOnly ParseViewDate(string? text) =>
        DateOnly.ParseExact(text ?? throw new FormatException("A widget view returned a row without a date."), ViewDateFormat, CultureInfo.InvariantCulture);
}
