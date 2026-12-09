using ClientPortal.Application.Common.Caching;
using ClientPortal.Infrastructure.Caching;
using ClientPortal.Infrastructure.Options;
using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.DependencyInjection;
using MicrosoftOptions = Microsoft.Extensions.Options.Options;

namespace ClientPortal.UnitTests.Infrastructure;

public sealed class HybridCacheServiceTests : IDisposable
{
    private readonly ServiceProvider _provider;
    private readonly ICacheService _cache;
    private int _factoryCalls;

    public HybridCacheServiceTests()
    {
        _provider = new ServiceCollection().AddHybridCache().Services.BuildServiceProvider();
        _cache = new HybridCacheService(_provider.GetRequiredService<HybridCache>(), MicrosoftOptions.Create(new CacheOptions()));
    }

    public void Dispose() => _provider.Dispose();

    [Fact]
    public async Task Values_are_created_once_and_then_served_from_the_cache()
    {
        Assert.Equal("v1", await Get("orders:7", CacheTags.Client(7)));
        Assert.Equal("v1", await Get("orders:7", CacheTags.Client(7)));
        Assert.Equal(1, _factoryCalls);
    }

    [Fact]
    public async Task Concurrent_requests_for_a_key_run_the_factory_once()
    {
        var gate = new TaskCompletionSource();
        var calls = 0;

        async ValueTask<string> SlowFactory(CancellationToken _)
        {
            Interlocked.Increment(ref calls);
            await gate.Task;
            return "value";
        }

        var requests = Enumerable.Range(0, 10).Select(_ => _cache.GetOrCreateAsync<string>("slow", SlowFactory).AsTask()).ToList();
        gate.SetResult();

        Assert.All(await Task.WhenAll(requests), v => Assert.Equal("value", v));
        Assert.Equal(1, calls);
    }

    [Fact]
    public async Task Removing_a_tag_drops_only_that_clients_entries()
    {
        await Get("asn-grid:7:1", CacheTags.ClientAsns(7));
        await Get("asn-widget:7", CacheTags.ClientAsns(7));
        await Get("asn-grid:8:1", CacheTags.ClientAsns(8));

        await _cache.RemoveByTagAsync(CacheTags.ClientAsns(7));

        Assert.Equal("v4", await Get("asn-grid:7:1", CacheTags.ClientAsns(7)));
        Assert.Equal("v5", await Get("asn-widget:7", CacheTags.ClientAsns(7)));
        Assert.Equal("v3", await Get("asn-grid:8:1", CacheTags.ClientAsns(8)));
    }

    [Fact]
    public async Task Removing_a_key_drops_that_entry()
    {
        await Get("k", null);
        await _cache.RemoveAsync("k");

        Assert.Equal("v2", await Get("k", null));
    }

    [Fact]
    public void Tags_are_scoped_to_one_client()
    {
        Assert.NotEqual(CacheTags.ClientAsns(7), CacheTags.ClientAsns(8));
        Assert.NotEqual(CacheTags.ClientAsns(7), CacheTags.ClientOrders(7));
        Assert.StartsWith(CacheTags.Client(7) + ":", CacheTags.ClientInventory(7));
    }

    private ValueTask<string> Get(string key, string? tag) =>
        _cache.GetOrCreateAsync(
            key,
            _ => ValueTask.FromResult($"v{Interlocked.Increment(ref _factoryCalls)}"),
            tag is null ? null : new[] { tag });
}
