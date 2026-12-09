using System.Text;
using System.Xml;
using System.Xml.Linq;
using ClientPortal.Application.Common.Exceptions;
using ClientPortal.Infrastructure.Options;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Polly;

namespace ClientPortal.Infrastructure.LegacyXmlApi;

internal sealed class OwdXmlApiClient(HttpClient httpClient, IOptions<XmlApiOptions> options, ILogger<OwdXmlApiClient> log)
    : IOwdXmlApiClient
{
    public async Task<XDocument> SendAsync(string clientId, string clientAuthorization, Action<XmlWriter> writeRequest, CancellationToken cancellationToken = default)
    {
        var requestXml = OwdXmlRequest.Build(options.Value.ApiVersion, clientId, clientAuthorization, writeRequest);
        string responseXml;

        try
        {
            using var content = new StringContent(requestXml, Encoding.UTF8, "text/xml");
            using var response = await httpClient.PostAsync((Uri?)null, content, cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                log.LogWarning("The XML API answered HTTP {StatusCode}", (int)response.StatusCode);
                throw new ExternalServiceException(OwdXmlResponse.ServiceName,
                    new HttpRequestException($"HTTP {(int)response.StatusCode}", null, response.StatusCode));
            }

            responseXml = await response.Content.ReadAsStringAsync(cancellationToken);
        }
        catch (Exception ex) when (ex is HttpRequestException or ExecutionRejectedException ||
                                   (ex is OperationCanceledException && !cancellationToken.IsCancellationRequested))
        {
            // Connection, DNS or TLS failure, a timeout, or an open circuit breaker.
            log.LogWarning(ex, "The XML API call failed");
            throw new ExternalServiceException(OwdXmlResponse.ServiceName, ex);
        }

        return OwdXmlResponse.EnsureSuccess(responseXml);
    }
}
