using System.Net;
using System.Text.Json;
using ClientPortal.IntegrationTests.Infrastructure;
using ClientPortal_API.DTOs.v1;
using NSubstitute;
using NSubstitute.ExceptionExtensions;

namespace ClientPortal.IntegrationTests.Characterization;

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

    public static TheoryData<string> DashboardRoutes() => new()
    {
        "client", "sales-orders", "asn-inventory", "returns",
    };

    [Theory]
    [MemberData(nameof(WidgetRoutes))]
    public async Task Widget_for_another_client_returns_401_without_calling_the_service(string widget)
    {
        using var client = _factory.CreateClientFor(OwnClient);

        using var response = await client.GetAsync($"/api/v1/widgets/{widget}/{OtherClient}");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        var error = await response.ReadErrorAsync();
        Assert.All(error.ErrorResponses, e => Assert.Equal("WIDGET_GET", e.ErrorCode));
        Assert.Empty(_factory.Widgets.ReceivedCalls());
    }

    [Theory]
    [MemberData(nameof(DashboardRoutes))]
    public async Task Dashboard_for_another_client_returns_401_without_calling_the_service(string dashboard)
    {
        using var client = _factory.CreateClientFor(OwnClient);

        using var response = await client.GetAsync($"/api/v1/dashboard/{dashboard}/{OtherClient}");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Empty(_factory.Dashboards.ReceivedCalls());
    }

    [Fact]
    public async Task Todays_orders_widget_returns_the_service_result_with_its_json_names()
    {
        _factory.Widgets.GetTodaysOrdersWidget(OwnClient).Returns(new WidgetDTO.GetTodaysOrders
        {
            AtWarehouseCount = 1,
            ShippedCount = 3,
            OnHoldCount = 2,
            FulfilmentStatusPercent = 50,
        });
        using var client = _factory.CreateClientFor(OwnClient);

        using var response = await client.GetAsync($"/api/v1/widgets/todays-orders/{OwnClient}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var json = await response.ReadJsonAsync();
        Assert.Equal(1, json.GetProperty("atWarehouse").GetInt32());
        Assert.Equal(3, json.GetProperty("shipped").GetInt32());
        Assert.Equal(2, json.GetProperty("onHold").GetInt32());
        Assert.Equal(50, json.GetProperty("fulfilmentStatusPercent").GetInt32());
    }

    [Fact]
    public async Task List_widget_returns_a_json_array()
    {
        _factory.Widgets.GetShippedOrdersWidget(OwnClient).Returns(new List<WidgetDTO.GetShippedOrders>
        {
            new(), new(),
        });
        using var client = _factory.CreateClientFor(OwnClient);

        using var response = await client.GetAsync($"/api/v1/widgets/shipped-orders/{OwnClient}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var json = await response.ReadJsonAsync();
        Assert.Equal(JsonValueKind.Array, json.ValueKind);
        Assert.Equal(2, json.GetArrayLength());
    }

    [Fact]
    public async Task Client_dashboard_returns_the_service_result()
    {
        _factory.Dashboards.GetClientDashboard(OwnClient).Returns(new DashboardDTO.GetClient());
        using var client = _factory.CreateClientFor(OwnClient);

        using var response = await client.GetAsync($"/api/v1/dashboard/client/{OwnClient}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        await _factory.Dashboards.Received(1).GetClientDashboard(OwnClient);
    }

    [Fact]
    public async Task Unexpected_service_error_returns_500_with_the_error_body()
    {
        _factory.Widgets.GetTodaysOrdersWidget(OwnClient).ThrowsAsync(new InvalidOperationException("database unavailable"));
        using var client = _factory.CreateClientFor(OwnClient);

        using var response = await client.GetAsync($"/api/v1/widgets/todays-orders/{OwnClient}");

        Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
        var error = await response.ReadErrorAsync();
        Assert.Equal(2, error.ErrorResponses.Length);
        Assert.Equal("WIDGET_GET", error.ErrorResponses[0].ErrorCode);
        Assert.Equal("Error retrieving Widget.", error.ErrorResponses[0].ErrorMessage);
        Assert.Null(error.ErrorResponses[0].ErrorInfoUrl);
    }

    [Fact]
    public async Task Service_error_mentioning_not_found_returns_404()
    {
        // Current behaviour (plan B9): the status comes from the exception's message text.
        _factory.Widgets.GetTodaysOrdersWidget(OwnClient).ThrowsAsync(new InvalidOperationException("Client not found"));
        using var client = _factory.CreateClientFor(OwnClient);

        using var response = await client.GetAsync($"/api/v1/widgets/todays-orders/{OwnClient}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
