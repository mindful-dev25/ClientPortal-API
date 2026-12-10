using System.Text.Json.Serialization;
using ClientPortal.Application.Widgets;

namespace ClientPortal.Application.Dashboard;

/// <summary>The ASN and inventory dashboard.</summary>
public sealed record AsnInventoryDashboard
{
    [JsonPropertyName("asn")]
    public required AsnWidget Asn { get; init; }

    [JsonPropertyName("inventory")]
    public required InventoryWidget Inventory { get; init; }
}
