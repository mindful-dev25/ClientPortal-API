using System.Text.Json.Serialization;

namespace ClientPortal.Application.Widgets;

/// <summary>Products per stock problem.</summary>
public sealed record InventoryWidget
{
    [JsonPropertyName("lowStockProductCount")]
    public int LowStockProductCount { get; init; }

    [JsonPropertyName("outOfStockProductCount")]
    public int OutOfStockProductCount { get; init; }

    [JsonPropertyName("damagedProductCount")]
    public int DamagedProductCount { get; init; }
}
