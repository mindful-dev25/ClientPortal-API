using System.Text.Json.Serialization;
using ClientPortal.Application.Widgets;

namespace ClientPortal.Application.Dashboard;

/// <summary>The sales orders dashboard.</summary>
public sealed record SalesOrdersDashboard
{
    [JsonPropertyName("todaysOrders")]
    public required TodaysOrdersWidget TodaysOrders { get; init; }

    [JsonPropertyName("shippedOrders")]
    public IReadOnlyList<DailyChannelTotals> ShippedOrders { get; init; } = [];

    [JsonPropertyName("salesOrdersByChannel")]
    public required SalesOrdersByChannelWidget SalesOrdersByChannel { get; init; }

    [JsonPropertyName("topSellingItems")]
    public IReadOnlyList<TopSellingItem> TopSellingItems { get; init; } = [];

    [JsonPropertyName("salesOrdersByShipMethod")]
    public IReadOnlyList<DailyShipMethodTotals> SalesOrdersByShipMethod { get; init; } = [];
}
