using System.Text.Json.Serialization;

namespace ClientPortal.Application.Widgets;

/// <summary>One of the ten best-selling items. v1 fills product id, SKU and name all with the inventory number.</summary>
public sealed record TopSellingItem
{
    [JsonPropertyName("productId")]
    public string? ProductId { get; init; }

    [JsonPropertyName("soldQuantity")]
    public int SoldQuantity { get; init; }

    /// <summary>1 for the best seller.</summary>
    [JsonPropertyName("soldRank")]
    public int SoldRank { get; init; }

    [JsonPropertyName("sku")]
    public string? Sku { get; init; }

    [JsonPropertyName("name")]
    public string? Name { get; init; }
}
