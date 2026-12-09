using System.Text.Json.Serialization;

namespace ClientPortal_API.DTOs.v1
{
    public partial class WidgetDTO
    {
        public class GetTodaysOrders
        {
            [JsonPropertyName("atWarehouse")]
            public int AtWarehouseCount { get; set; } = 0;

            [JsonPropertyName("backorderActive")]
            public int BackorderActiveCount { get; set; } = 0;

            [JsonPropertyName("backorderOnHold")]
            public int BackorderOnHoldCount { get; set; } = 0;

            [JsonPropertyName("shipped")]
            public int ShippedCount { get; set; } = 0;

            [JsonPropertyName("onHold")]
            public int OnHoldCount { get; set; } = 0;

            [JsonPropertyName("void")]
            public int VoidCount { get; set; } = 0;

            [JsonPropertyName("unknown")]
            public int UnknownCount { get; set; } = 0;

            [JsonPropertyName("fulfilmentStatusPercent")]
            public int FulfilmentStatusPercent { get; set; } = 0;
        }
    }
}
