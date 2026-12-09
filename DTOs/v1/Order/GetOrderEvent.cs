using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace ClientPortal_API.DTOs.v1.Order
{
    public partial class OrderDTO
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
            public string CreatedDate { get; set; }

            [JsonPropertyName("creator")]
            public string Creator { get; set; } = string.Empty;
        }

        public class PostOrderEvent
        {
            [JsonPropertyName("orderId")]
            public int OrderId { get; set; }

            [JsonPropertyName("type")]
            [Required(ErrorMessage = "The Event Type is a required field")]
            [Range(0, 7, ErrorMessage = "Event Types range from 0 to 7. In order: 0 - General, 1 - Comment, 2 - EmailSent, 3 - Handling, 4 - Edit, 5 - Finance, 6 - Elvis, 7 - Backorder")]
            public OrderEventType EventType { get; set; }

            [JsonPropertyName("message")]
            [Required]
            public string? EventMessage { get; set; }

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
