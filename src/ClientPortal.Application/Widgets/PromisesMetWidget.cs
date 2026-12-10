using System.Text.Json.Serialization;

namespace ClientPortal.Application.Widgets;

/// <summary>On-time and accuracy figures.</summary>
public sealed record PromisesMetWidget
{
    [JsonPropertyName("onTimePercent")]
    public int OnTimePercent { get; init; }

    [JsonPropertyName("fulfilmentAccuracyPercent")]
    public int FulfilmentAccuracyPercent { get; init; }

    [JsonPropertyName("fulfilmentSavings")]
    public int FulfilmentSavings { get; init; }
}
