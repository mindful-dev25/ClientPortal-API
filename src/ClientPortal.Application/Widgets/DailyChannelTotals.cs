using System.Text.Json.Serialization;

namespace ClientPortal.Application.Widgets;

/// <summary>Counts per sales channel for one day (shipped orders, returned orders, returned units).</summary>
public sealed record DailyChannelTotals
{
    /// <summary>yyyy-MM-dd.</summary>
    [JsonPropertyName("date")]
    public string Date { get; init; } = string.Empty;

    [JsonPropertyName("channels")]
    public IReadOnlyList<ChannelTotal> Channels { get; init; } = [];
}
