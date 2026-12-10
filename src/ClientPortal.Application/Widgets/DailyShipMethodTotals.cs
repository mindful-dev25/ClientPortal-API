using System.Text.Json.Serialization;

namespace ClientPortal.Application.Widgets;

/// <summary>Orders per ship method for one day.</summary>
public sealed record DailyShipMethodTotals
{
    /// <summary>yyyy-MM-dd.</summary>
    [JsonPropertyName("date")]
    public string Date { get; init; } = string.Empty;

    [JsonPropertyName("methods")]
    public IReadOnlyList<ShipMethodTotal> Methods { get; init; } = [];
}
