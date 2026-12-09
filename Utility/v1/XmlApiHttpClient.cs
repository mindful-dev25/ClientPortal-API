using System.Net.Security;
using System.Security.Cryptography;

namespace ClientPortal_API.Utility.v1;

/// <summary>
/// HttpClient setup for the OWD XML API.
/// <list type="bullet">
/// <item>Clients come from IHttpClientFactory instead of a new HttpClient per service instance,
/// which risked socket exhaustion (plan item B7).</item>
/// <item>TLS certificates are validated (plan item S3). If the XML API host uses a certificate that is not
/// publicly trusted, set <c>XMLAPI:PinnedCertificateSha256</c> to its SHA-256 thumbprint: that one certificate
/// is then accepted, and no other.</item>
/// </list>
/// </summary>
public static class XmlApiHttpClient
{
    public const string UserAgent = "ClientPortal-API-Client/1.0";

    public static IHttpClientBuilder AddXmlApiClient<TClient, TImplementation>(this IServiceCollection services, TimeSpan timeout)
        where TClient : class
        where TImplementation : class, TClient
    {
        return services
            .AddHttpClient<TClient, TImplementation>((provider, client) =>
            {
                var config = provider.GetRequiredService<IConfiguration>();
                var hostUrl = config["XMLAPI:HOST_URL"]
                    ?? throw new InvalidOperationException("Configuration value XMLAPI:HOST_URL is missing.");

                client.BaseAddress = new Uri(hostUrl);
                client.Timeout = timeout;
                client.DefaultRequestHeaders.Add("User-Agent", UserAgent);
            })
            .ConfigurePrimaryHttpMessageHandler(provider =>
                CreateHandler(provider.GetRequiredService<IConfiguration>()["XMLAPI:PinnedCertificateSha256"]));
    }

    private static HttpMessageHandler CreateHandler(string? pinnedSha256)
    {
        var handler = new HttpClientHandler();

        if (!string.IsNullOrWhiteSpace(pinnedSha256))
        {
            var pinned = pinnedSha256.Replace(":", string.Empty).Replace(" ", string.Empty);

            handler.ServerCertificateCustomValidationCallback = (_, certificate, _, errors) =>
                errors == SslPolicyErrors.None ||
                (certificate is not null &&
                 string.Equals(certificate.GetCertHashString(HashAlgorithmName.SHA256), pinned, StringComparison.OrdinalIgnoreCase));
        }

        return handler;
    }
}
