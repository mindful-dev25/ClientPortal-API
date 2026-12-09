using ClientPortal.Application.Common.Caching;
using ClientPortal.Infrastructure.Options;
using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.Options;

namespace ClientPortal.Infrastructure.Caching;

/// <summary>
/// <see cref="ICacheService"/> on .NET's HybridCache: one factory call per key under concurrent requests
/// (no stampede), tag-based invalidation, and an optional distributed second level later without code changes.
/// Values are stored serialized, so callers always get their own copy.
/// </summary>
internal sealed class HybridCacheService(HybridCache cache, IOptions<CacheOptions> options) : ICacheService
{
    public ValueTask<T> GetOrCreateAsync<T>(
        string key,
        Func<CancellationToken, ValueTask<T>> factory,
        IReadOnlyCollection<string>? tags = null,
        CancellationToken cancellationToken = default)
    {
        var lifetime = TimeSpan.FromSeconds(options.Value.AbsoluteTTL);
        var entryOptions = new HybridCacheEntryOptions { Expiration = lifetime, LocalCacheExpiration = lifetime };

        return cache.GetOrCreateAsync(key, factory, entryOptions, tags, cancellationToken);
    }

    public ValueTask RemoveAsync(string key, CancellationToken cancellationToken = default) =>
        cache.RemoveAsync(key, cancellationToken);

    public ValueTask RemoveByTagAsync(string tag, CancellationToken cancellationToken = default) =>
        cache.RemoveByTagAsync(tag, cancellationToken);
}
