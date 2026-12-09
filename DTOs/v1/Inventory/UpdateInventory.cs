using Microsoft.Extensions.Diagnostics.HealthChecks;
using System.Text.Json.Serialization;

namespace ClientPortal_API.DTOs.v1.Inventory
{
    public partial class UpdateInventoryDTO
    {
        public class UpdateInventorySku
        {
            [JsonPropertyName("skuData")]
            public UpdateInventorySkuData SkuData { get; set; }
            
            [JsonPropertyName("fieldsToUpdate")]
            public List<string> FieldsToUpdate { get; set; }
            
            
        }

        public class UpdateInventorySkuData
        {
            
            [JsonPropertyName("sku")]
            public string sku { get; set; }
            
            [JsonPropertyName("type")]
            public string type { get; set; }
            
            [JsonPropertyName("supplier")]
            public string supplier { get; set; }
            
            [JsonPropertyName("supplier_sku")]
            public string supplier_sku { get; set; }
            
            [JsonPropertyName("unit_price")]
            public string unit_price { get; set; }
            
            [JsonPropertyName("unit_cost")]
            public string unit_cost { get; set; }
            
            [JsonPropertyName("title")]
            public string title { get; set; }
            
            [JsonPropertyName("description")]
            public string description { get; set; }
            
            [JsonPropertyName("color")]
            public string color { get; set; }
            
            [JsonPropertyName("size")]
            public string size { get; set; }
            
            [JsonPropertyName("reorder_alert_qty")]
            public string reorder_alert_qty { get; set; }
            
            [JsonPropertyName("weight")]
            public string weight { get; set; }
            
            [JsonPropertyName("height")]
            public string height { get; set; }
            
            [JsonPropertyName("width")]
            public string width { get; set; }
            
            [JsonPropertyName("length")]
            public string length { get; set; }
            
            [JsonPropertyName("customs_desc")]
            public string customs_desc { get; set; }
            
            [JsonPropertyName("customs_value")]
            public string customs_value { get; set; }
            
            [JsonPropertyName("packing_instructions")]
            public string packing_instructions { get; set; }
            
            [JsonPropertyName("notes")]
            public string notes { get; set; }
            
            [JsonPropertyName("image_url")]
            public string image_url { get; set; }
            
            [JsonPropertyName("thumb_url")]
            public string thumb_url { get; set; }
            
            [JsonPropertyName("web_url")]
            public string web_url { get; set; }
            
            [JsonPropertyName("groupname")]
            public string groupname { get; set; }
            
            [JsonPropertyName("case_qty")]
            public string case_qty { get; set; }
            
            [JsonPropertyName("master_case_qty")]
            public string master_case_qty { get; set; }
            
            [JsonPropertyName("default_facility_code")]
            public string default_facility_code { get; set; }
            
            [JsonPropertyName("cubic_feet")]
            public string cubic_feet { get; set; }
        }
        
        
        
    }
}
