using System.Text.Json.Serialization;

namespace ClientPortal.Application.Widgets;

/// <summary>A single total (average returns, average units returned).</summary>
public sealed record TotalWidget
{
    [JsonPropertyName("total")]
    public int Total { get; init; }
}
