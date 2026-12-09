using System.Text.Json.Serialization;

namespace ClientPortal_API.Schemas.v1
{
    public partial class OrderSchema
    {
        public class GetOrderEvent
        {
            [JsonPropertyName("id")]
            public int Id { get; set; }

            [JsonPropertyName("orderId")]
            public int OrderId { get; set; }

            [JsonPropertyName("type")]
            public OrderEventType EventType { get; set; }

            [JsonPropertyName("message")]
            public string? EventMessage { get; set; }

            [JsonPropertyName("createdDate")]
            public DateTime CreatedDate { get; set; }

            [JsonPropertyName("creator")]
            public string Creator { get; set; } = string.Empty;
        }
    }

    public enum OrderEventType
    {
        General = 0,

        Comment = 1,

        EmailSent = 2,

        Handling = 3,

        Edit = 4,

        Finance = 5,

        Elvis = 6,

        Backorder = 7
    }
}
