using System.Text.Json.Serialization;

namespace ClientPortal_API.DTOs.v1
{
    public partial class WidgetDTO
    {
        public class GetAsn
        {
            [JsonPropertyName("pendingCount")]
            public int PendingCount { get; set; }

            [JsonPropertyName("receivedCount")]
            public int ReceivedCount { get; set; }

            [JsonPropertyName("partialReceiptCount")]
            public int PartialReceiptCount { get; set; }

            [JsonPropertyName("cancelledCount")]
            public int CancelledCount { get; set; }
            
        }
    }
}
