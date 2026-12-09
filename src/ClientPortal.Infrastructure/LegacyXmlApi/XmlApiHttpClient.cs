using System.Net.Security;
using System.Security.Cryptography;
using ClientPortal.Infrastructure.Options;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace ClientPortal.Infrastructure.LegacyXmlApi;

/// <summary>
/// HttpClient setup for the OWD XML API, shared by <see cref="IOwdXmlApiClient"/>, the health check and the
/// legacy XML services.
/// <list type="bullet">
/// <item>Clients come from IHttpClientFactory instead of a new HttpClient per service instance (plan B7).</item>
/// <item>TLS certificates are validated (plan S3). If the XML API host uses a certificate that is not publicly
/// trusted, set <c>XMLAPI:PinnedCertificateSha256</c> to its SHA-256 thumbprint: that one certificate is then
/// accepted, and no other.</item>
/// </list>
/// </summary>
public static class XmlApiHttpClient
{
    public const string UserAgent = "ClientPortal-API-Client/1.0";

    /// <summary>Registers a typed client for the XML API (base address, timeout, user agent, TLS).</summary>
    public static IHttpClientBuilder AddXmlApiClient<TClient, TImplementation>(this IServiceCollection services, TimeSpan timeout)
        where TClient : class
        where TImplementation : class, TClient
    {
        return services
            .AddHttpClient<TClient, TImplementation>((provider, client) =>
                Configure(client, provider.GetRequiredService<IOptions<XmlApiOptions>>().Value, timeout))
            .ConfigurePrimaryHttpMessageHandler(provider =>
                CreateHandler(provider.GetRequiredService<IOptions<XmlApiOptions>>().Value.PinnedCertificateSha256));
    }

    internal static void Configure(HttpClient client, XmlApiOptions options, TimeSpan timeout)
    {
        client.BaseAddress = new Uri(options.HostUrl);
        client.Timeout = timeout;
        client.DefaultRequestHeaders.Add("User-Agent", UserAgent);
    }

    internal static HttpMessageHandler CreateHandler(string? pinnedSha256)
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
