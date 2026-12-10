using System.Text.Json.Serialization;
using ClientPortal.Application.Widgets;

namespace ClientPortal.Application.Dashboard;

/// <summary>The returns dashboard. Not served by any route yet: see IDashboardService.</summary>
public sealed record ReturnsDashboard
{
    [JsonPropertyName("returnedOrders")]
    public IReadOnlyList<DailyChannelTotals> ReturnedOrders { get; init; } = [];

    [JsonPropertyName("averageReturns")]
    public required TotalWidget AverageReturns { get; init; }

    [JsonPropertyName("averageUnitsReturned")]
    public required TotalWidget AverageUnitsReturned { get; init; }

    [JsonPropertyName("returnedUnits")]
    public IReadOnlyList<DailyChannelTotals> ReturnedUnits { get; init; } = [];

    [JsonPropertyName("topReturnedItems")]
    public IReadOnlyList<TopReturnedItem> TopReturnedItems { get; init; } = [];
}
