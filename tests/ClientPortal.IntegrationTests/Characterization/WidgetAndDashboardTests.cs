using System.Net;
using ClientPortal.Api.Common;
using ClientPortal.Application.Common.Exceptions;
using ClientPortal.Application.Widgets;
using ClientPortal.IntegrationTests.Infrastructure;
using NSubstitute;
using NSubstitute.ExceptionExtensions;

namespace ClientPortal.IntegrationTests.Characterization;

/// <summary>
/// Widgets and dashboards, migrated in Phase 4. The widget repository is faked; the real service,
/// controller and exception handler run. Pins the v1 routes, JSON names and error bodies.
/// </summary>
public sealed class WidgetAndDashboardTests : IClassFixture<ClientPortalApiFactory>
{
    private const int OwnClient = 7;
    private const int OtherClient = 8;

    private readonly ClientPortalApiFactory _factory;

    public WidgetAndDashboardTests(ClientPortalApiFactory factory)
    {
        _factory = factory;
        _factory.ResetFakes();
    }

    public static TheoryData<string> WidgetRoutes() => new()
    {
        "todays-orders", "shipped-orders", "sales-orders-by-channel", "top-selling-items",
        "sales-orders-by-ship-method", "promises-met", "asn", "receives", "inventory",
    };

    public static TheoryData<string, string> DashboardRoutes() => new()
    {
        { "client", "CLIENT_DASHBOARD_GET" },
        { "sales-orders", "SALES_ORDERS_DASHBOARD_GET" },
        { "asn-inventory", "ASN_INVENTORY_DASHBOARD_GET" },
        { "returns", "RETURNS_DASHBOARD_GET" },
    };

    [Theory]
    [MemberData(nameof(WidgetRoutes))]
    public async Task Widget_for_another_client_returns_401_without_reading_data(string widget)
    {
        using var client = _factory.CreateClientFor(OwnClient);

        using var response = await client.GetAsync($"/api/v1/widgets/{widget}/{OtherClient}");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        var error = await response.ReadErrorAsync();
        Assert.Equal(2, error.ErrorResponses.Length);
        Assert.All(error.ErrorResponses, e => Assert.Equal("WIDGET_GET", e.ErrorCode));
        Assert.Equal("Error retrieving Widget.", error.ErrorResponses[0].ErrorMessage);
        Assert.EndsWith($"for Client Id: {OtherClient}", error.ErrorResponses[0].ErrorDetails);
        Assert.Empty(_factory.WidgetData.ReceivedCalls());
    }

    [Theory]
    [MemberData(nameof(DashboardRoutes))]
    public async Task Dashboard_for_another_client_returns_401_without_reading_data(string dashboard, string errorCode)
    {
        using var client = _factory.CreateClientFor(OwnClient);

        using var response = await client.GetAsync($"/api/v1/dashboard/{dashboard}/{OtherClient}");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        var error = await response.ReadErrorAsync();
        Assert.All(error.ErrorResponses, e => Assert.Equal(errorCode, e.ErrorCode));
        Assert.Empty(_factory.WidgetData.ReceivedCalls());
    }

    [Theory]
    [MemberData(nameof(WidgetRoutes))]
    public async Task Every_widget_returns_200_for_the_callers_own_client_with_no_data(string widget)
    {
        using var client = _factory.CreateClientFor(OwnClient);

        using var response = await client.GetAsync($"/api/v1/widgets/{widget}/{OwnClient}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Todays_orders_widget_has_the_v1_json_names()
    {
        _factory.WidgetData.GetOrderStatusCountsAsync(OwnClient, Arg.Any<DateOnly>(), Arg.Any<CancellationToken>()).Returns(new[]
        {
            new StatusCount("At Warehouse", 1),
            new StatusCount("Shipped", 3),
            new StatusCount("On Hold", 2),
        });
        using var client = _factory.CreateClientFor(OwnClient);

        using var response = await client.GetAsync($"/api/v1/widgets/todays-orders/{OwnClient}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(
            """{"atWarehouse":1,"backorderActive":0,"backorderOnHold":0,"shipped":3,"onHold":2,"void":0,"unknown":0,"fulfilmentStatusPercent":50}""",
            await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task Shipped_orders_widget_is_an_array_of_days_with_channels()
    {
        _factory.WidgetData.GetShippedOrdersAsync(OwnClient, Arg.Any<CancellationToken>()).Returns(new[]
        {
            new DailyChannelCount(new DateOnly(2026, 3, 2), "Web", 4),
            new DailyChannelCount(new DateOnly(2026, 3, 1), "Amazon", 1),
        });
        using var client = _factory.CreateClientFor(OwnClient);

        using var response = await client.GetAsync($"/api/v1/widgets/shipped-orders/{OwnClient}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(
            """[{"date":"2026-03-02","channels":[{"name":"Web","total":4}]},{"date":"2026-03-01","channels":[{"name":"Amazon","total":1}]}]""",
            await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task Client_dashboard_has_the_v1_sections()
    {
        using var client = _factory.CreateClientFor(OwnClient);

        using var response = await client.GetAsync($"/api/v1/dashboard/client/{OwnClient}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var json = await response.ReadJsonAsync();
        Assert.Equal(
            new[] { "promisesMet", "todaysOrders", "asn", "receives", "inventory" },
            json.EnumerateObject().Select(p => p.Name));
    }

    [Fact]
    public async Task Sales_orders_dashboard_has_the_v1_sections()
    {
        using var client = _factory.CreateClientFor(OwnClient);

        using var response = await client.GetAsync($"/api/v1/dashboard/sales-orders/{OwnClient}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var json = await response.ReadJsonAsync();
        Assert.Equal(
            new[] { "todaysOrders", "shippedOrders", "salesOrdersByChannel", "topSellingItems", "salesOrdersByShipMethod" },
            json.EnumerateObject().Select(p => p.Name));
    }

    [Theory]
    [InlineData("asn-inventory")]
    [InlineData("returns")] // v1 bug kept: the returns route serves the ASN and inventory dashboard.
    public async Task Asn_inventory_and_returns_routes_return_the_asn_and_inventory_dashboard(string dashboard)
    {
        _factory.WidgetData.GetAsnStatusCountsAsync(OwnClient, Arg.Any<CancellationToken>()).Returns(new[] { new StatusCount("Pending", 5) });
        using var client = _factory.CreateClientFor(OwnClient);

        using var response = await client.GetAsync($"/api/v1/dashboard/{dashboard}/{OwnClient}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var json = await response.ReadJsonAsync();
        Assert.Equal(new[] { "asn", "inventory" }, json.EnumerateObject().Select(p => p.Name));
        Assert.Equal(5, json.GetProperty("asn").GetProperty("pendingCount").GetInt32());
    }

    [Fact]
    public async Task Unexpected_error_returns_500_with_the_v1_error_body()
    {
        _factory.WidgetData.GetOrderStatusCountsAsync(OwnClient, Arg.Any<DateOnly>(), Arg.Any<CancellationToken>())
            .ThrowsAsync(new InvalidOperationException("database unavailable"));
        using var client = _factory.CreateClientFor(OwnClient);

        using var response = await client.GetAsync($"/api/v1/widgets/todays-orders/{OwnClient}");

        Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
        var error = await response.ReadErrorAsync();
        Assert.Equal(2, error.ErrorResponses.Length);
        Assert.All(error.ErrorResponses, e => Assert.Equal("WIDGET_GET", e.ErrorCode));
        Assert.Equal("Error retrieving Widget.", error.ErrorResponses[0].ErrorMessage);
        Assert.Equal($"An error occurred while retrieving Todays Orders Widget for Client Id: {OwnClient}", error.ErrorResponses[0].ErrorDetails);
        Assert.Null(error.ErrorResponses[0].ErrorInfoUrl);
        Assert.Equal(ApiExceptionHandler.GenericMessage, error.ErrorResponses[1].ErrorMessage);
    }

    [Fact]
    public async Task Dashboard_error_uses_the_dashboard_code_and_summary()
    {
        _factory.WidgetData.GetPromisesMetAsync(OwnClient, Arg.Any<CancellationToken>()).ThrowsAsync(new InvalidOperationException("boom"));
        using var client = _factory.CreateClientFor(OwnClient);

        using var response = await client.GetAsync($"/api/v1/dashboard/client/{OwnClient}");

        Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
        var error = await response.ReadErrorAsync();
        Assert.All(error.ErrorResponses, e => Assert.Equal("CLIENT_DASHBOARD_GET", e.ErrorCode));
        Assert.Equal("Error retrieving Dashboard.", error.ErrorResponses[0].ErrorMessage);
    }

    [Fact]
    public async Task NotFoundException_returns_404()
    {
        _factory.WidgetData.GetOrderStatusCountsAsync(OwnClient, Arg.Any<DateOnly>(), Arg.Any<CancellationToken>())
            .ThrowsAsync(new NotFoundException("Client 7 does not exist."));
        using var client = _factory.CreateClientFor(OwnClient);

        using var response = await client.GetAsync($"/api/v1/widgets/todays-orders/{OwnClient}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
