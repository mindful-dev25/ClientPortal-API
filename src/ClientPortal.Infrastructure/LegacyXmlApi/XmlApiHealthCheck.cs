using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace ClientPortal.Infrastructure.LegacyXmlApi;

/// <summary>Health-check tags. Checks tagged <see cref="Ready"/> run on <c>/health/ready</c>.</summary>
public static class HealthTags
{
    public const string Ready = "ready";
}

/// <summary>
/// Readiness check for the OWD XML API: can we reach it over TLS? Any HTTP answer counts as reachable
/// (the API only accepts POSTed XML, so a HEAD may well get 405). A connection, DNS, TLS or timeout
/// failure is unhealthy. Uses the same HttpClient setup as the XML services (base address, certificate pin).
/// </summary>
public sealed class XmlApiHealthCheck : IHealthCheck
{
    private readonly HttpClient _httpClient;

    public XmlApiHealthCheck(HttpClient httpClient) => _httpClient = httpClient;

    public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        try
        {
            using var request = new HttpRequestMessage(HttpMethod.Head, requestUri: (Uri?)null);
            using var response = await _httpClient.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cancellationToken);

            return HealthCheckResult.Healthy($"XML API answered with HTTP {(int)response.StatusCode}.");
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            return HealthCheckResult.Unhealthy("XML API is unreachable.", ex);
        }
    }
}
