using System.Text.Json.Serialization;
using ClientPortal.Application.Widgets;

namespace ClientPortal.Application.Dashboard;

/// <summary>The client home dashboard.</summary>
public sealed record ClientDashboard
{
    [JsonPropertyName("promisesMet")]
    public required PromisesMetWidget PromisesMet { get; init; }

    [JsonPropertyName("todaysOrders")]
    public required TodaysOrdersWidget TodaysOrders { get; init; }

    [JsonPropertyName("asn")]
    public required AsnWidget Asn { get; init; }

    [JsonPropertyName("receives")]
    public required ReceivesWidget Receives { get; init; }

    [JsonPropertyName("inventory")]
    public required InventoryWidget Inventory { get; init; }
}
