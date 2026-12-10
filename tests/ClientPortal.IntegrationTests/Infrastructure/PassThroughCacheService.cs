using ClientPortal.Application.Common.Caching;

namespace ClientPortal.IntegrationTests.Infrastructure;

/// <summary>An <see cref="ICacheService"/> that caches nothing, so values never leak from one test to the next.</summary>
public sealed class PassThroughCacheService : ICacheService
{
    public ValueTask<T> GetOrCreateAsync<T>(
        string key,
        Func<CancellationToken, ValueTask<T>> factory,
        IReadOnlyCollection<string>? tags = null,
        CancellationToken cancellationToken = default) => factory(cancellationToken);

    public ValueTask RemoveAsync(string key, CancellationToken cancellationToken = default) => ValueTask.CompletedTask;

    public ValueTask RemoveByTagAsync(string tag, CancellationToken cancellationToken = default) => ValueTask.CompletedTask;
}
