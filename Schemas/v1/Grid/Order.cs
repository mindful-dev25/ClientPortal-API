using System.Text.Json.Serialization;

namespace ClientPortal_API.Schemas.v1
{
    public partial class Grid
    {
        public class Order
        {
            [JsonPropertyName("orderId")]
            public int orderId { get; set; }
            
            [JsonPropertyName("customerName")]
            public string? CustomerName { get; set; }

            [JsonPropertyName("owdReference")]
            public string? OwdReference { get; set; }

            [JsonPropertyName("orderReferenceNumber")]
            public string? OrderReferenceNumber { get; set; }

            [JsonPropertyName("orderStatus")]
            public string? OrderStatus { get; set; }

            [JsonPropertyName("receivedDate")]
            public string? ReceivedDate { get; set; }

            [JsonPropertyName("shippedDate")]
            public string? ShipDate { get; set; }

            [JsonPropertyName("orderTotal")]
            public decimal OrderTotal { get; set; }

            [JsonPropertyName("notes")]
            public string? Notes { get; set; }

            [JsonPropertyName("comments")]
            public string? Comments { get; set; }

            [JsonPropertyName("clientId")]
            public int ClientId { get; set; }
        }        
    }
}

