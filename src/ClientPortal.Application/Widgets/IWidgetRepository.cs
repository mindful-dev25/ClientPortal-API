namespace ClientPortal.Application.Widgets;

/// <summary>
/// Reads the widget views. Every method filters by <c>clientId</c>. Where the order of rows decides the
/// order of groups in the response, the method says so; keep it, the frontend shows them in that order.
/// </summary>
public interface IWidgetRepository
{
    /// <summary>Order counts per status for orders placed on <paramref name="orderDate"/>.</summary>
    Task<IReadOnlyList<StatusCount>> GetOrderStatusCountsAsync(int clientId, DateOnly orderDate, CancellationToken cancellationToken);

    /// <summary>Shipped orders per day and channel, ordered by the view's ship-date text, descending (v1's order).</summary>
    Task<IReadOnlyList<DailyChannelCount>> GetShippedOrdersAsync(int clientId, CancellationToken cancellationToken);

    /// <summary>Orders per day and channel, highest count first.</summary>
    Task<IReadOnlyList<DailyChannelCount>> GetOrdersByChannelAsync(int clientId, CancellationToken cancellationToken);

    /// <summary>The <paramref name="top"/> best-selling items, highest quantity first.</summary>
    Task<IReadOnlyList<ItemSales>> GetTopSellingItemsAsync(int clientId, int top, CancellationToken cancellationToken);

    /// <summary>Orders per day and ship method, highest count first.</summary>
    Task<IReadOnlyList<DailyShipMethodCount>> GetOrdersByShipMethodAsync(int clientId, CancellationToken cancellationToken);

    Task<PromisesMetRow?> GetPromisesMetAsync(int clientId, CancellationToken cancellationToken);

    Task<IReadOnlyList<StatusCount>> GetAsnStatusCountsAsync(int clientId, CancellationToken cancellationToken);

    Task<ReceivesRow?> GetReceivesAsync(int clientId, CancellationToken cancellationToken);

    Task<IReadOnlyList<StatusCount>> GetInventoryStatusCountsAsync(int clientId, CancellationToken cancellationToken);

    Task<IReadOnlyList<DailyChannelCount>> GetReturnedOrdersAsync(int clientId, CancellationToken cancellationToken);

    Task<int?> GetAverageReturnsAsync(int clientId, CancellationToken cancellationToken);

    Task<int?> GetAverageUnitsReturnedAsync(int clientId, CancellationToken cancellationToken);

    Task<IReadOnlyList<DailyChannelCount>> GetReturnedUnitsAsync(int clientId, CancellationToken cancellationToken);

    Task<IReadOnlyList<TopReturnedItemRow>> GetTopReturnedItemsAsync(int clientId, CancellationToken cancellationToken);
}
