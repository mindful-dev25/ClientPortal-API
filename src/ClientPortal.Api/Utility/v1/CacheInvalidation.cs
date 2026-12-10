using System.Collections.Concurrent;
using ClientPortal.Application.Common.Caching;
using Microsoft.Extensions.Primitives;

namespace ClientPortal_API.Utility.v1;

/// <summary>Cache keys shared between the services that write and the services that read them.</summary>
public static class CacheKeys
{
    public static string AsnGridRegion(int clientId) => $"region:grid_asn:{clientId}";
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
    /// After an ASN write: drop that client's cached ASN grid pages (legacy IMemoryCache) and everything the
    /// new cache holds about its ASNs (the ASN widget, which the dashboards are built from). Other clients'
    /// entries are untouched.
    /// </summary>
    public static async Task InvalidateAsnDataAsync(this ICacheInvalidator invalidator, ICacheService cache, int clientId)
    {
        invalidator.InvalidateRegion(CacheKeys.AsnGridRegion(clientId));
        await cache.RemoveByTagAsync(CacheTags.ClientAsns(clientId));
    }
}
