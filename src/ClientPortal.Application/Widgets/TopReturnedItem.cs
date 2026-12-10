using System.Text.Json.Serialization;

namespace ClientPortal.Application.Widgets;

/// <summary>One of the most returned items. Field names and types are v1's, quirks included.</summary>
public sealed record TopReturnedItem
{
    /// <summary>The view's product id as a number (v1 converted it; a non-numeric id fails the request).</summary>
    [JsonPropertyName("productId")]
    public int ProductId { get; init; }

    [JsonPropertyName("returnQuantity")]
    public int ReturnQuantity { get; init; }

    /// <summary>Named "soldRank" in v1's JSON.</summary>
    [JsonPropertyName("soldRank")]
    public int ReturnRank { get; init; }

    /// <summary>The view's SKU as a number, as v1 did.</summary>
    [JsonPropertyName("sku")]
    public int Sku { get; init; }

    [JsonPropertyName("name")]
    public string Name { get; init; } = string.Empty;
}
