using System.Text.Json.Serialization;

namespace ClientPortal.Application.Widgets;

/// <summary>Receipts, and how many did not conform.</summary>
public sealed record ReceivesWidget
{
    [JsonPropertyName("total")]
    public int Total { get; init; }

    [JsonPropertyName("nonconforming")]
    public int Nonconforming { get; init; }
}
