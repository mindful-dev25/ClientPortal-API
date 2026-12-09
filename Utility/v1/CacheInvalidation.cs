using System.Collections.Concurrent;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Primitives;

namespace ClientPortal_API.Utility.v1;

/// <summary>Cache keys shared between the services that write and the services that read them.</summary>
public static class CacheKeys
{
    public static string AsnGridRegion(int clientId) => $"region:grid_asn:{clientId}";
    public static string AsnWidget(int clientId) => $"asn_widget_{clientId}";
    public static string ClientDashboard(int clientId) => $"client_dashboard_{clientId}";
    public static string AsnInventoryDashboard(int clientId) => $"asn_inventory_dashboard_{clientId}";
}

/// <summary>
/// Removes groups ("regions") of cache entries at once. Entries opt in by adding
/// <see cref="GetChangeToken"/> as an expiration token.
/// Replaces CacheUtility, which read MemoryCache internals by reflection and, because of a
/// always-true condition, cleared the whole cache on every ASN write (plan item B1).
/// </summary>
public interface ICacheInvalidator
{
    IChangeToken GetChangeToken(string region);

    void InvalidateRegion(string region);
}

public sealed class CacheInvalidator : ICacheInvalidator
{
    private readonly ConcurrentDictionary<string, CancellationTokenSource> _regions = new(StringComparer.Ordinal);

    public IChangeToken GetChangeToken(string region) =>
        new CancellationChangeToken(_regions.GetOrAdd(region, _ => new CancellationTokenSource()).Token);

    public void InvalidateRegion(string region)
    {
        // Not disposed on purpose: a reader may still be registering a callback on this token.
        if (_regions.TryRemove(region, out var source))
        {
            source.Cancel();
        }
    }
}

public static class AsnCacheInvalidation
{
    /// <summary>
    /// After an ASN write: drop that client's cached ASN grid pages, plus the ASN widget and the
    /// dashboards that show ASN data. Other clients' entries are untouched.
    /// </summary>
    public static void InvalidateAsnData(this IMemoryCache cache, ICacheInvalidator invalidator, int clientId)
    {
        invalidator.InvalidateRegion(CacheKeys.AsnGridRegion(clientId));
        cache.Remove(CacheKeys.AsnWidget(clientId));
        cache.Remove(CacheKeys.ClientDashboard(clientId));
        cache.Remove(CacheKeys.AsnInventoryDashboard(clientId));
    }
}
