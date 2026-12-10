namespace ClientPortal.Application.Widgets;

/// <summary>
/// Dashboard widgets. Every method takes the client from the route and checks it is the caller's own
/// (<see cref="Common.Exceptions.ClientAccessDeniedException"/>, 401) before reading anything. Results are
/// cached per client; ASN writes drop the ASN widget (tag <see cref="Common.Caching.CacheTags.ClientAsns"/>).
/// </summary>
public interface IWidgetService
{
    Task<TodaysOrdersWidget> GetTodaysOrdersAsync(int clientId, CancellationToken cancellationToken);

    Task<IReadOnlyList<DailyChannelTotals>> GetShippedOrdersAsync(int clientId, CancellationToken cancellationToken);

    Task<SalesOrdersByChannelWidget> GetSalesOrdersByChannelAsync(int clientId, CancellationToken cancellationToken);

    Task<IReadOnlyList<TopSellingItem>> GetTopSellingItemsAsync(int clientId, CancellationToken cancellationToken);

    Task<IReadOnlyList<DailyShipMethodTotals>> GetSalesOrdersByShipMethodAsync(int clientId, CancellationToken cancellationToken);

    Task<PromisesMetWidget> GetPromisesMetAsync(int clientId, CancellationToken cancellationToken);

    Task<AsnWidget> GetAsnAsync(int clientId, CancellationToken cancellationToken);

    Task<ReceivesWidget> GetReceivesAsync(int clientId, CancellationToken cancellationToken);

    Task<InventoryWidget> GetInventoryAsync(int clientId, CancellationToken cancellationToken);

    Task<IReadOnlyList<DailyChannelTotals>> GetReturnedOrdersAsync(int clientId, CancellationToken cancellationToken);

    Task<TotalWidget> GetAverageReturnsAsync(int clientId, CancellationToken cancellationToken);

    Task<TotalWidget> GetAverageUnitsReturnedAsync(int clientId, CancellationToken cancellationToken);

    Task<IReadOnlyList<DailyChannelTotals>> GetReturnedUnitsAsync(int clientId, CancellationToken cancellationToken);

    Task<IReadOnlyList<TopReturnedItem>> GetTopReturnedItemsAsync(int clientId, CancellationToken cancellationToken);
}
