using System.Text.Json.Serialization;

namespace ClientPortal_API.Schemas.v1
{
    public partial class ShipMethodSchema
    {
        public class ShipMethodList
        {
            [JsonPropertyName("listValue")]
            public string? ListValue { get; set; }
            [JsonPropertyName("referenceNum")]
            public string? ReferenceNum { get; set; }
        }
    }
}
