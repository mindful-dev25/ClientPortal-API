using System.Xml;
using System.Xml.Linq;

namespace ClientPortal.Infrastructure.LegacyXmlApi;

/// <summary>
/// One client for every OWD XML API call, replacing the duplicated request/response code in the legacy
/// XML services. Errors come back as typed exceptions (see <see cref="OwdXmlResponse.EnsureSuccess"/>);
/// transport failures and timeouts are <see cref="Application.Common.Exceptions.ExternalServiceException"/> (502).
/// </summary>
public interface IOwdXmlApiClient
{
    /// <param name="clientId">Sent as <c>client_id</c>. Must come from the caller's token, never from the request.</param>
    /// <param name="clientAuthorization">Sent as <c>client_authorization</c>.</param>
    /// <param name="writeRequest">Writes the inner request element.</param>
    /// <param name="cancellationToken">Cancels the HTTP call.</param>
    Task<XDocument> SendAsync(string clientId, string clientAuthorization, Action<XmlWriter> writeRequest, CancellationToken cancellationToken = default);
}
