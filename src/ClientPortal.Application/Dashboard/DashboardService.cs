using ClientPortal.Application.Widgets;

namespace ClientPortal.Application.Dashboard;

/// <summary>
/// Builds each dashboard from the (cached) widgets. v1 also cached each dashboard as a whole; that copy
/// only duplicated the widget entries and had to be invalidated separately, so it is gone. Widgets are read
/// one after the other, as in v1, so a dashboard never opens more than one database connection at a time.
/// </summary>
internal sealed class DashboardService(IWidgetService widgets) : IDashboardService
{
    public async Task<ClientDashboard> GetClientDashboardAsync(int clientId, CancellationToken cancellationToken) => new()
    {
        PromisesMet = await widgets.GetPromisesMetAsync(clientId, cancellationToken),
        TodaysOrders = await widgets.GetTodaysOrdersAsync(clientId, cancellationToken),
        Asn = await widgets.GetAsnAsync(clientId, cancellationToken),
        Receives = await widgets.GetReceivesAsync(clientId, cancellationToken),
        Inventory = await widgets.GetInventoryAsync(clientId, cancellationToken),
    };

    public async Task<SalesOrdersDashboard> GetSalesOrdersDashboardAsync(int clientId, CancellationToken cancellationToken) => new()
    {
        TodaysOrders = await widgets.GetTodaysOrdersAsync(clientId, cancellationToken),
        ShippedOrders = await widgets.GetShippedOrdersAsync(clientId, cancellationToken),
        SalesOrdersByChannel = await widgets.GetSalesOrdersByChannelAsync(clientId, cancellationToken),
        TopSellingItems = await widgets.GetTopSellingItemsAsync(clientId, cancellationToken),
        SalesOrdersByShipMethod = await widgets.GetSalesOrdersByShipMethodAsync(clientId, cancellationToken),
    };

    public async Task<AsnInventoryDashboard> GetAsnInventoryDashboardAsync(int clientId, CancellationToken cancellationToken) => new()
    {
        Asn = await widgets.GetAsnAsync(clientId, cancellationToken),
        Inventory = await widgets.GetInventoryAsync(clientId, cancellationToken),
    };

    public async Task<ReturnsDashboard> GetReturnsDashboardAsync(int clientId, CancellationToken cancellationToken) => new()
    {
        ReturnedOrders = await widgets.GetReturnedOrdersAsync(clientId, cancellationToken),
        AverageReturns = await widgets.GetAverageReturnsAsync(clientId, cancellationToken),
        AverageUnitsReturned = await widgets.GetAverageUnitsReturnedAsync(clientId, cancellationToken),
        ReturnedUnits = await widgets.GetReturnedUnitsAsync(clientId, cancellationToken),
        TopReturnedItems = await widgets.GetTopReturnedItemsAsync(clientId, cancellationToken),
    };
}
