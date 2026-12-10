using ClientPortal.Application.Common.Caching;
using ClientPortal.Application.Common.Exceptions;
using ClientPortal.Application.Common.Security;
using ClientPortal.Application.Dashboard;
using ClientPortal.Application.Widgets;
using NSubstitute;

namespace ClientPortal.UnitTests.Features;

public sealed class WidgetServiceTests
{
    private const int OwnClient = 7;

    private readonly IWidgetRepository _repository = Substitute.For<IWidgetRepository>();
    private readonly ICacheService _cache = Substitute.For<ICacheService>();
    private readonly FixedClock _clock = new(new DateTimeOffset(2026, 5, 20, 23, 30, 0, TimeSpan.Zero));
    private readonly List<(string Key, IReadOnlyCollection<string>? Tags)> _cacheCalls = new();
    private readonly WidgetService _service;

    public WidgetServiceTests()
    {
        var user = Substitute.For<ICurrentUser>();
        user.ClientId.Returns(OwnClient);
        _service = new WidgetService(_repository, user, _cache, _clock);

        // A cache that records the key and tags, then runs the factory.
        SetUpPassThrough<TodaysOrdersWidget>();
        SetUpPassThrough<AsnWidget>();
        SetUpPassThrough<InventoryWidget>();
        SetUpPassThrough<PromisesMetWidget>();
        SetUpPassThrough<ReceivesWidget>();
    }

    [Fact]
    public async Task Another_clients_widget_is_refused_before_cache_or_database()
    {
        await Assert.ThrowsAsync<ClientAccessDeniedException>(() => _service.GetAsnAsync(8, CancellationToken.None));

        Assert.Empty(_repository.ReceivedCalls());
        Assert.Empty(_cache.ReceivedCalls());
    }

    [Fact]
    public async Task Todays_orders_ask_for_the_servers_local_date()
    {
        await _service.GetTodaysOrdersAsync(OwnClient, CancellationToken.None);

        await _repository.Received(1).GetOrderStatusCountsAsync(OwnClient, DateOnly.FromDateTime(_clock.GetLocalNow().DateTime), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Widgets_are_cached_per_client_and_tagged_for_invalidation()
    {
        await _service.GetTodaysOrdersAsync(OwnClient, CancellationToken.None);
        await _service.GetAsnAsync(OwnClient, CancellationToken.None);
        await _service.GetInventoryAsync(OwnClient, CancellationToken.None);

        Assert.Equal("widget:todays-orders:7", _cacheCalls[0].Key);
        Assert.Equal(new[] { CacheTags.Client(OwnClient) }, _cacheCalls[0].Tags);
        Assert.Equal(new[] { CacheTags.Client(OwnClient), CacheTags.ClientAsns(OwnClient) }, _cacheCalls[1].Tags);
        Assert.Equal(new[] { CacheTags.Client(OwnClient), CacheTags.ClientInventory(OwnClient) }, _cacheCalls[2].Tags);
    }

    [Fact]
    public async Task Missing_single_row_widgets_are_zeros_not_null()
    {
        Assert.Equal(new PromisesMetWidget(), await _service.GetPromisesMetAsync(OwnClient, CancellationToken.None));
        Assert.Equal(new ReceivesWidget(), await _service.GetReceivesAsync(OwnClient, CancellationToken.None));
    }

    [Fact]
    public async Task Dashboards_are_built_from_the_widgets()
    {
        var widgets = Substitute.For<IWidgetService>();
        var asn = new AsnWidget { PendingCount = 3 };
        var inventory = new InventoryWidget { DamagedProductCount = 2 };
        widgets.GetAsnAsync(OwnClient, Arg.Any<CancellationToken>()).Returns(asn);
        widgets.GetInventoryAsync(OwnClient, Arg.Any<CancellationToken>()).Returns(inventory);

        var dashboard = await new DashboardService(widgets).GetAsnInventoryDashboardAsync(OwnClient, CancellationToken.None);

        Assert.Same(asn, dashboard.Asn);
        Assert.Same(inventory, dashboard.Inventory);
    }

    private void SetUpPassThrough<T>()
    {
        _cache.GetOrCreateAsync(Arg.Any<string>(), Arg.Any<Func<CancellationToken, ValueTask<T>>>(), Arg.Any<IReadOnlyCollection<string>?>(), Arg.Any<CancellationToken>())
            .Returns(call =>
            {
                _cacheCalls.Add((call.ArgAt<string>(0), call.ArgAt<IReadOnlyCollection<string>?>(2)));
                return call.ArgAt<Func<CancellationToken, ValueTask<T>>>(1)(CancellationToken.None);
            });
    }

    private sealed class FixedClock(DateTimeOffset utcNow) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => utcNow;

        public override TimeZoneInfo LocalTimeZone => TimeZoneInfo.Utc;
    }
}
