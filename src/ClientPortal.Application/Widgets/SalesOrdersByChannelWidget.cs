using System.Text.Json.Serialization;

namespace ClientPortal.Application.Widgets;

/// <summary>Orders per channel for today and the current month, quarter and year to date.</summary>
public sealed record SalesOrdersByChannelWidget
{
    [JsonPropertyName("day")]
    public IReadOnlyList<ChannelTotal> Day { get; init; } = [];

    [JsonPropertyName("month")]
    public IReadOnlyList<ChannelTotal> Month { get; init; } = [];

    [JsonPropertyName("quarter")]
    public IReadOnlyList<ChannelTotal> Quarter { get; init; } = [];

    [JsonPropertyName("year")]
    public IReadOnlyList<ChannelTotal> Year { get; init; } = [];
}
