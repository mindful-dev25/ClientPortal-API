using System.Text;
using System.Xml;

namespace ClientPortal.Infrastructure.LegacyXmlApi;

/// <summary>
/// Builds the <c>OWD_API_REQUEST</c> envelope. The output is byte-for-byte what the legacy XML services
/// send (including the <c>utf-16</c> declaration that XmlWriter writes for a StringBuilder), so the XML API
/// sees no difference.
/// </summary>
public static class OwdXmlRequest
{
    /// <param name="apiVersion">The <c>api_version</c> attribute.</param>
    /// <param name="clientId">The <c>client_id</c> attribute.</param>
    /// <param name="clientAuthorization">The <c>client_authorization</c> attribute (legacy Blowfish key).</param>
    /// <param name="writeRequest">Writes the inner request element, for example <c>OWD_ORDER_HOLD_REQUEST</c>.</param>
    public static string Build(string apiVersion, string clientId, string clientAuthorization, Action<XmlWriter> writeRequest)
    {
        var xml = new StringBuilder();

        using (var writer = XmlWriter.Create(xml))
        {
            writer.WriteStartDocument();
            writer.WriteStartElement("OWD_API_REQUEST");
            writer.WriteAttributeString("api_version", apiVersion);
            writer.WriteAttributeString("client_id", clientId);
            writer.WriteAttributeString("client_authorization", clientAuthorization);
            writeRequest(writer);
            writer.WriteEndElement();
            writer.WriteEndDocument();
        }

        return xml.ToString();
    }
}
