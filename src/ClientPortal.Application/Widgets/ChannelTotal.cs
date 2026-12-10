using System.Text.Json.Serialization;

namespace ClientPortal.Application.Widgets;

/// <summary>A count for one sales channel.</summary>
public sealed record ChannelTotal
{
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    [JsonPropertyName("total")]
    public int Total { get; init; }
}
