using System.Text.Json.Serialization;

namespace ClientPortal_API.DTOs.v1.ShipMethodList
{
    public partial class ShipMethodListDTO
    {
        public class GetShipMethodList
        {
            [JsonPropertyName("ListValue")]
            public string? ListValue { get; set; }
            [JsonPropertyName("ReferenceNum")]
            public string? ReferenceNum { get; set; }
        }
    }
}
