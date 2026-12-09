using ClientPortal_API.Utility.v1;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Primitives;

namespace ClientPortal.IntegrationTests.Unit;

/// <summary>Plain unit tests for the Phase 1 helpers in Utility/v1.</summary>
public sealed class UtilityTests
{
    // ---------- B1: ASN cache invalidation ----------

    [Fact]
    public void Invalidating_asn_data_drops_that_clients_grid_pages_widget_and_dashboards_only()
    {
        using var cache = new MemoryCache(new MemoryCacheOptions());
        var invalidator = new CacheInvalidator();

        void SetGridPage(int clientId, string key) => cache.Set(key, "page", new MemoryCacheEntryOptions()
            .AddExpirationToken(invalidator.GetChangeToken(CacheKeys.AsnGridRegion(clientId))));

        SetGridPage(7, "grid_asn_7_page_1");
        SetGridPage(7, "grid_asn_7_page_2");
        SetGridPage(8, "grid_asn_8_page_1");
        cache.Set(CacheKeys.AsnWidget(7), "widget");
        cache.Set(CacheKeys.ClientDashboard(7), "dashboard");
        cache.Set(CacheKeys.AsnInventoryDashboard(7), "dashboard");
        cache.Set(CacheKeys.AsnWidget(8), "widget");

        cache.InvalidateAsnData(invalidator, clientId: 7);

        Assert.False(cache.TryGetValue("grid_asn_7_page_1", out _));
        Assert.False(cache.TryGetValue("grid_asn_7_page_2", out _));
        Assert.False(cache.TryGetValue(CacheKeys.AsnWidget(7), out _));
        Assert.False(cache.TryGetValue(CacheKeys.ClientDashboard(7), out _));
        Assert.False(cache.TryGetValue(CacheKeys.AsnInventoryDashboard(7), out _));

        Assert.True(cache.TryGetValue("grid_asn_8_page_1", out _));
        Assert.True(cache.TryGetValue(CacheKeys.AsnWidget(8), out _));
    }

    [Fact]
    public void Grid_pages_cached_after_an_invalidation_are_kept_until_the_next_one()
    {
        using var cache = new MemoryCache(new MemoryCacheOptions());
        var invalidator = new CacheInvalidator();
        invalidator.InvalidateRegion(CacheKeys.AsnGridRegion(7));

        cache.Set("grid_asn_7_page_1", "page", new MemoryCacheEntryOptions()
            .AddExpirationToken(invalidator.GetChangeToken(CacheKeys.AsnGridRegion(7))));

        Assert.True(cache.TryGetValue("grid_asn_7_page_1", out _));
    }

    // ---------- B9: error classification ----------

    [Theory]
    [InlineData("ASN 5 does not exist")]
    [InlineData("Order NOT FOUND")]
    public void Not_found_messages_become_NotFoundException(string message)
    {
        Assert.IsType<NotFoundException>(KnownErrors.FromStoredProcedure(message));
        Assert.IsType<NotFoundException>(KnownErrors.FromXmlApi(message));
    }

    [Fact]
    public void Other_messages_keep_their_previous_status()
    {
        // Stored procedure errors were 500s, XML API errors 400s.
        Assert.IsType<InvalidOperationException>(KnownErrors.FromStoredProcedure("Arithmetic overflow"));
        Assert.IsType<ArgumentException>(KnownErrors.FromXmlApi("Invalid SKU"));
    }

    // ---------- B4: content type ----------

    [Theory]
    [InlineData("application/json", true)]
    [InlineData("application/json; charset=utf-8", true)]
    [InlineData("Application/JSON", true)]
    [InlineData("text/plain", false)]
    [InlineData("application/xml", false)]
    [InlineData("", false)]
    public void Json_content_type_check(string contentType, bool expected)
    {
        Assert.Equal(expected, RequestValidation.IsJsonContentType(new StringValues(contentType)));
    }
}
