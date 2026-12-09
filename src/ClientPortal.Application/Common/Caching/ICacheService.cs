namespace ClientPortal.Application.Common.Caching;

/// <summary>
/// Read-through cache. Entries carry tags so that a write can drop everything it affects for one client
/// (see <see cref="CacheTags"/>), instead of hand-maintained key lists.
/// </summary>
public interface ICacheService
{
    /// <summary>Returns the cached value for <paramref name="key"/>, or runs <paramref name="factory"/> once and caches its result.</summary>
    ValueTask<T> GetOrCreateAsync<T>(
        string key,
        Func<CancellationToken, ValueTask<T>> factory,
        IReadOnlyCollection<string>? tags = null,
        CancellationToken cancellationToken = default);

    ValueTask RemoveAsync(string key, CancellationToken cancellationToken = default);

    /// <summary>Drops every entry that was cached with <paramref name="tag"/>.</summary>
    ValueTask RemoveByTagAsync(string tag, CancellationToken cancellationToken = default);
}
