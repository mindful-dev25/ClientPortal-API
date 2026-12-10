using System.Text.Json.Serialization;

namespace ClientPortal.Application.Widgets;

/// <summary>ASNs per status.</summary>
public sealed record AsnWidget
{
    [JsonPropertyName("pendingCount")]
    public int PendingCount { get; init; }

    [JsonPropertyName("receivedCount")]
    public int ReceivedCount { get; init; }

    [JsonPropertyName("partialReceiptCount")]
    public int PartialReceiptCount { get; init; }

    [JsonPropertyName("cancelledCount")]
    public int CancelledCount { get; init; }
}
