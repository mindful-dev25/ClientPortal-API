using ClientPortal.Application.Common.Caching;
using ClientPortal.Application.Common.Security;

namespace ClientPortal.Application.Widgets;

internal sealed class WidgetService(
    IWidgetRepository widgets,
    ICurrentUser currentUser,
    ICacheService cache,
    TimeProvider clock) : IWidgetService
{
    public Task<TodaysOrdersWidget> GetTodaysOrdersAsync(int clientId, CancellationToken cancellationToken) =>
        Cached(clientId, "todays-orders", async ct =>
            WidgetCalculations.TodaysOrders(await widgets.GetOrderStatusCountsAsync(clientId, Today(), ct)), cancellationToken);

    public Task<IReadOnlyList<DailyChannelTotals>> GetShippedOrdersAsync(int clientId, CancellationToken cancellationToken) =>
        Cached(clientId, "shipped-orders", async ct =>
            WidgetCalculations.PerDay(await widgets.GetShippedOrdersAsync(clientId, ct)), cancellationToken);

    public Task<SalesOrdersByChannelWidget> GetSalesOrdersByChannelAsync(int clientId, CancellationToken cancellationToken) =>
        Cached(clientId, "sales-orders-by-channel", async ct =>
            WidgetCalculations.SalesOrdersByChannel(await widgets.GetOrdersByChannelAsync(clientId, ct), Today()), cancellationToken);

    public Task<IReadOnlyList<TopSellingItem>> GetTopSellingItemsAsync(int clientId, CancellationToken cancellationToken) =>
        Cached(clientId, "top-selling-items", async ct =>
            WidgetCalculations.TopSellingItems(await widgets.GetTopSellingItemsAsync(clientId, WidgetCalculations.TopSellingItemCount, ct)), cancellationToken);

    public Task<IReadOnlyList<DailyShipMethodTotals>> GetSalesOrdersByShipMethodAsync(int clientId, CancellationToken cancellationToken) =>
        Cached(clientId, "sales-orders-by-ship-method", async ct =>
            WidgetCalculations.PerDay(await widgets.GetOrdersByShipMethodAsync(clientId, ct)), cancellationToken);

    public Task<PromisesMetWidget> GetPromisesMetAsync(int clientId, CancellationToken cancellationToken) =>
        Cached(clientId, "promises-met", async ct =>
            await widgets.GetPromisesMetAsync(clientId, ct) is { } row
                ? new PromisesMetWidget { OnTimePercent = row.OnTimePercent, FulfilmentAccuracyPercent = row.FulfilmentAccuracyPercent, FulfilmentSavings = row.FulfilmentSavings }
                : new PromisesMetWidget(),
            cancellationToken);

    public Task<AsnWidget> GetAsnAsync(int clientId, CancellationToken cancellationToken) =>
        Cached(clientId, "asn", async ct =>
            WidgetCalculations.Asn(await widgets.GetAsnStatusCountsAsync(clientId, ct)), cancellationToken,
            CacheTags.ClientAsns(clientId));

    public Task<ReceivesWidget> GetReceivesAsync(int clientId, CancellationToken cancellationToken) =>
        Cached(clientId, "receives", async ct =>
            await widgets.GetReceivesAsync(clientId, ct) is { } row
                ? new ReceivesWidget { Total = row.Total, Nonconforming = row.Nonconforming }
                : new ReceivesWidget(),
            cancellationToken);

    public Task<InventoryWidget> GetInventoryAsync(int clientId, CancellationToken cancellationToken) =>
        Cached(clientId, "inventory", async ct =>
            WidgetCalculations.Inventory(await widgets.GetInventoryStatusCountsAsync(clientId, ct)), cancellationToken,
            CacheTags.ClientInventory(clientId));

    public Task<IReadOnlyList<DailyChannelTotals>> GetReturnedOrdersAsync(int clientId, CancellationToken cancellationToken) =>
        Cached(clientId, "returned-orders", async ct =>
            WidgetCalculations.PerDay(await widgets.GetReturnedOrdersAsync(clientId, ct)), cancellationToken);

    public Task<TotalWidget> GetAverageReturnsAsync(int clientId, CancellationToken cancellationToken) =>
        Cached(clientId, "average-returns", async ct =>
            new TotalWidget { Total = await widgets.GetAverageReturnsAsync(clientId, ct) ?? 0 }, cancellationToken);

    public Task<TotalWidget> GetAverageUnitsReturnedAsync(int clientId, CancellationToken cancellationToken) =>
        Cached(clientId, "average-units-returned", async ct =>
            new TotalWidget { Total = await widgets.GetAverageUnitsReturnedAsync(clientId, ct) ?? 0 }, cancellationToken);

    public Task<IReadOnlyList<DailyChannelTotals>> GetReturnedUnitsAsync(int clientId, CancellationToken cancellationToken) =>
        Cached(clientId, "returned-units", async ct =>
            WidgetCalculations.PerDay(await widgets.GetReturnedUnitsAsync(clientId, ct)), cancellationToken);

    public Task<IReadOnlyList<TopReturnedItem>> GetTopReturnedItemsAsync(int clientId, CancellationToken cancellationToken) =>
        Cached(clientId, "top-returned-items", async ct =>
            (IReadOnlyList<TopReturnedItem>)(await widgets.GetTopReturnedItemsAsync(clientId, ct)).Select(WidgetCalculations.TopReturnedItem).ToList(),
            cancellationToken);

    /// <summary>The server's local date, as v1 used (DateTime.Today).</summary>
    private DateOnly Today() => DateOnly.FromDateTime(clock.GetLocalNow().DateTime);

    /// <summary>Checks access first (nothing is read or cached for another client), then reads through the cache.</summary>
    private async Task<T> Cached<T>(int clientId, string widget, Func<CancellationToken, Task<T>> load, CancellationToken cancellationToken, params string[] extraTags)
    {
        currentUser.EnsureCanAccessClient(clientId);

        var tags = new[] { CacheTags.Client(clientId) }.Concat(extraTags).ToArray();
        return await cache.GetOrCreateAsync<T>($"widget:{widget}:{clientId}", async ct => await load(ct), tags, cancellationToken);
    }
}
