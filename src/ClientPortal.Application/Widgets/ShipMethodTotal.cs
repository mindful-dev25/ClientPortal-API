using System.Text.Json.Serialization;

namespace ClientPortal.Application.Widgets;

/// <summary>A count for one ship method.</summary>
public sealed record ShipMethodTotal
{
    [JsonPropertyName("name")]
    public string Name { get; init; } = string.Empty;

    [JsonPropertyName("total")]
    public int Total { get; init; }
}
