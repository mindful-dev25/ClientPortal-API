using System.Text.Json.Serialization;

namespace ClientPortal.Application.Widgets;

/// <summary>Today's orders per status, and the share already shipped. JSON names as in v1.</summary>
public sealed record TodaysOrdersWidget
{
    [JsonPropertyName("atWarehouse")]
    public int AtWarehouse { get; init; }

    [JsonPropertyName("backorderActive")]
    public int BackorderActive { get; init; }

    [JsonPropertyName("backorderOnHold")]
    public int BackorderOnHold { get; init; }

    [JsonPropertyName("shipped")]
    public int Shipped { get; init; }

    [JsonPropertyName("onHold")]
    public int OnHold { get; init; }

    /// <summary>Always 0: v1 never mapped a status to it. Void orders still count in the total.</summary>
    [JsonPropertyName("void")]
    public int Void { get; init; }

    [JsonPropertyName("unknown")]
    public int Unknown { get; init; }

    /// <summary>Shipped orders as a percentage of all of today's orders, rounded half to even.</summary>
    [JsonPropertyName("fulfilmentStatusPercent")]
    public int FulfilmentStatusPercent { get; init; }
}
