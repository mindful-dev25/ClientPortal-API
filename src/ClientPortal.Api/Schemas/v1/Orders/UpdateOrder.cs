using System.Text.Json.Serialization;

namespace ClientPortal_API.Schemas.v1
{
    public partial class UpdateOrderSchema
    {
        public class UpdateOrder
        {
            [JsonPropertyName("success")]
            public string Success { get; set; }

            [JsonPropertyName("message")]
            public string Message { get; set; }
        }
    }
}
