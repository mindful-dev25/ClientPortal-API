using AutoMapper;
using ClientPortal_API.DTOs.v1.Order;
using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace ClientPortal_API.Services.v1.Orders.XMLService
{
    public class XmlOrderService : IXmlOrderService
    {
        
        private readonly IMapper _mapper;
        private readonly ILogger<IXmlOrderService> _log;
        private readonly HttpClient _httpClient;
        private readonly string _version = "2.9";
        private readonly IConfiguration _config;

        
        public XmlOrderService(IMapper mapper, IConfiguration config, ILogger<IXmlOrderService> logger)
        {
            _mapper = mapper;
            _log = logger;
            _config = config;
            var handler = new HttpClientHandler
            {
                ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
            };
            _httpClient = new HttpClient(handler)
            {
                BaseAddress = new Uri(_config["XMLAPI:HOST_URL"]),
                Timeout = TimeSpan.FromSeconds(60)
            };
            _httpClient.DefaultRequestHeaders.Add("User-Agent", "ClientPortal-API-Client/1.0");
        }

        public async Task<string> HoldOrder(string clientId, string authCode, int orderId)
        {
            try
            {
                var xml = new StringBuilder();
                var settings = new XmlWriterSettings { Async = true };
                await using (var writer = XmlWriter.Create(xml, settings))
                {
                    await writer.WriteStartDocumentAsync();
                    writer.WriteStartElement("OWD_API_REQUEST");
                    writer.WriteAttributeString("api_version", _version);
                    writer.WriteAttributeString("client_id", clientId);
                    writer.WriteAttributeString("client_authorization", authCode);
                    writer.WriteStartElement("OWD_ORDER_HOLD_REQUEST");
                    writer.WriteAttributeString("clientOrderId", orderId.ToString());
                    await writer.WriteEndElementAsync();
                    await writer.WriteEndElementAsync();
                    await writer.WriteEndDocumentAsync();
                }
                var xmlString = xml.ToString();
                var content = new StringContent(xmlString, Encoding.UTF8, "text/xml");
            
                // Send the event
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
            } catch (HttpRequestException e)
            {
                _log.LogError(e, "Error occurred while sending HTTP request in HoldOrder method.");
                throw;
            }
            catch (Exception e)
            {
                _log.LogError(e, "An unexpected error occurred in HoldOrder method.");
                throw;
            }
        }

        public async Task<string> VoidOrder(string clientId, string authCode, int orderId)
        {
            try
            {
                var xml = new StringBuilder();
                var settings = new XmlWriterSettings { Async = true };
                await using (var writer = XmlWriter.Create(xml, settings))
                {
                    await writer.WriteStartDocumentAsync();
                    writer.WriteStartElement("OWD_API_REQUEST");
                    writer.WriteAttributeString("api_version", _version);
                    writer.WriteAttributeString("client_id", clientId);
                    writer.WriteAttributeString("client_authorization", authCode);
                    writer.WriteStartElement("OWD_ORDER_CANCEL_REQUEST");
                    writer.WriteAttributeString("clientOrderId", orderId.ToString());
                    await writer.WriteEndElementAsync();
                    await writer.WriteEndElementAsync();
                    await writer.WriteEndDocumentAsync();
                }

                var xmlString = xml.ToString();
                var content = new StringContent(xmlString, Encoding.UTF8, "text/xml");

                // Send the event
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
            }catch (HttpRequestException e)
            {
                _log.LogError(e, "Error occurred while sending HTTP request in VoidOrder method.");
                throw;
            }
            catch (Exception e)
            {
                _log.LogError(e, "An unexpected error occurred in VoidOrder method.");
                throw;
            }
        }
        
        public async Task<string> UpdateLineItems(string clientId, string authCode, int clientOrderId, List<UpdateOrderDTO.LineItemDTO> lineItems)
        {
            try
            {
                var xml = new StringBuilder();
                var settings = new XmlWriterSettings { Async = true };
                await using (var writer = XmlWriter.Create(xml, settings))
                {
                    await writer.WriteStartDocumentAsync();
                    writer.WriteStartElement("OWD_API_REQUEST");
                    writer.WriteAttributeString("api_version", _version);
                    writer.WriteAttributeString("client_id", clientId);
                    writer.WriteAttributeString("client_authorization", authCode);
                    writer.WriteStartElement("OWD_ORDER_UPDATE_REQUEST");
                    writer.WriteAttributeString("clientOrderId", clientOrderId.ToString());

                    writer.WriteStartElement("LINE_ITEMS");
                    foreach (UpdateOrderDTO.LineItemDTO item in lineItems)
                    {
                        writer.WriteStartElement("LINE_ITEM");
                        writer.WriteAttributeString("part_reference", item.PartReference);
                        writer.WriteAttributeString("description", item.Description);
                        writer.WriteAttributeString("requested", item.Requested.ToString());
                        writer.WriteAttributeString("cost", item.Cost.ToString());
                        writer.WriteAttributeString("backordered", item.Backordered.ToString().ToLower());
                        writer.WriteAttributeString("line_number", item.LineNumber.ToString());
                        await writer.WriteEndElementAsync();  // End LINE_ITEM element
                    }
                    await writer.WriteEndElementAsync();  // End LINE_ITEMS element

                    await writer.WriteEndElementAsync();  // End OWD_ORDER_UPDATE_REQUEST element
                    await writer.WriteEndElementAsync();  // End OWD_API_REQUEST element
                    await writer.WriteEndDocumentAsync(); // End XML document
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
                _log.LogError(e, "Error occurred while sending HTTP request in UpdateLineItems method.");
                throw;
            }
            catch (Exception e)
            {
                _log.LogError(e, "An unexpected error occurred in UpdateLineItems method.");
                throw;
            }
        }
    }
    
}
