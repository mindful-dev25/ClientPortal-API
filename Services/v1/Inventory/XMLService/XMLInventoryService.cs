using ClientPortal_API.DTOs.v1.Inventory;
using System.Reflection;
using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace ClientPortal_API.Services.v1.Inventory.XMLService
{
    public class XmlInventoryService : IXmlInventoryService
    {
        private readonly ILogger<IXmlInventoryService> _log;
        private readonly HttpClient _httpClient;
        private readonly string _version = "2.9";
        private readonly IConfiguration _config;

        public XmlInventoryService(IConfiguration config, ILogger<IXmlInventoryService> logger)
        {
            _log = logger;
            _config = config;
            var handler = new HttpClientHandler
            {
                ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
            };
            _httpClient = new HttpClient(handler)
            {
                BaseAddress = new Uri(_config["XMLAPI:HOST_URL"]),
                Timeout = TimeSpan.FromSeconds(30)
            };
            _httpClient.DefaultRequestHeaders.Add("User-Agent", "ClientPortal-API-Client/1.0");
        }
        
       public async Task<string> UpdateInventorySKU(string inventoryId, UpdateInventoryDTO.UpdateInventorySku inventory, List<string> fields, string clientId, string authCode)
{
    try
    {
        var xml = new StringBuilder();
        var settings = new XmlWriterSettings
        {
            Async = true
        };
        await using (var writer = XmlWriter.Create(xml, settings))
        {
            await writer.WriteStartDocumentAsync();
            writer.WriteStartElement("OWD_API_REQUEST");
            writer.WriteAttributeString("api_version", _version);
            writer.WriteAttributeString("client_id", clientId);
            writer.WriteAttributeString("client_authorization", authCode);

            writer.WriteStartElement("OWD_INVENTORY_UPDATE_REQUEST");
            writer.WriteAttributeString("sku", inventoryId.ToString());

            var availableAttributesMap = new Dictionary<string, string>
            {
                {"supplier", "SUPPLIER"},
                {"supplier_sku", "SUPPLIER_SKU"},
                {"unit_price", "UNIT_PRICE"},
                {"unit_cost", "UNIT_COST"},
                {"title", "TITLE"},
                {"description", "DESCRIPTION"},
                {"color", "COLOR"},
                {"size", "SIZE"},
                {"weight", "WEIGHT"},
                {"length", "LENGTH"},
                {"width", "WIDTH"},
                {"height", "HEIGHT"},
                {"cubic_feet", "CUBIC_FEET"},
                {"customs_desc", "CUSTOMS_DESC"},
                {"customs_value", "CUSTOMS_VALUE"},
                {"packing_instructions", "PACKING_INSTRUCTIONS"},
                {"notes", "NOTES"},
                {"image_url", "IMAGE_URL"},
                {"thumb_url", "THUMB_URL"},
                {"web_url", "WEB_URL"},
                {"groupname", "GROUPNAME"},
                {"case_qty", "CASE_QTY"},
                {"master_case_qty", "MASTER_CASE_QTY"},
                {"default_facility_code", "DEFAULT_FACILITY_CODE"}
            };

            foreach (string field in fields)
            {
                if (availableAttributesMap.TryGetValue(field, out string? attribute))
                {
                    PropertyInfo? propertyInfo = inventory.SkuData.GetType().GetProperty(field);
                    if (propertyInfo == null)
                    {
                        continue;
                    }

                    var value = propertyInfo.GetValue(inventory.SkuData)?.ToString();
                    writer.WriteElementString(attribute, value != null ? Conv(value) : " ");
                }
            }

            await writer.WriteEndElementAsync();  // End OWD_INVENTORY_UPDATE_REQUEST element
            await writer.WriteEndElementAsync();  // End OWD_API_REQUEST element
            await writer.WriteEndDocumentAsync();
        }

        var xmlString = xml.ToString();
        var content = new StringContent(xmlString, Encoding.UTF8, "text/xml");

        HttpResponseMessage response = await _httpClient.PostAsync("", content);
        response.EnsureSuccessStatusCode();
        string responseXml = await response.Content.ReadAsStringAsync();
        
        var xdoc = XDocument.Parse(responseXml);
        XElement? errorElement = xdoc.Descendants("OWD_API_RESPONSE").FirstOrDefault();
                
        // Check if the API returned an error.
        var errorResponse = (string)errorElement.Attribute("error_response");
        var results = (string)errorElement.Attribute("results");
        if (results == "ERROR")
        {
            throw new ArgumentException(errorResponse);
        }
        
        return responseXml;
    }
    catch (HttpRequestException e)
    {
        _log.LogError(e, "Error occurred while sending HTTP request in UpdateInventorySKU method.");
        throw;
    }
    catch (Exception e)
    {
        _log.LogError(e, "An unexpected error occurred in UpdateInventorySKU method.");
        throw;
    }
}
       private string Conv(string dirty)
       {
           return Encoding.UTF8.GetString(Encoding.GetEncoding("ISO-8859-1").GetBytes(dirty));
       }
    }
}
