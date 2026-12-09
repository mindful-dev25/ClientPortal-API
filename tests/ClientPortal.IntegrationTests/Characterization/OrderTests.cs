using System.Net;
using ClientPortal.IntegrationTests.Infrastructure;
using ClientPortal_API.DTOs.v1.Order;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using static ClientPortal.IntegrationTests.Infrastructure.HttpTestExtensions;

namespace ClientPortal.IntegrationTests.Characterization;

public sealed class OrderTests : IClassFixture<ClientPortalApiFactory>
{
    private const int OwnClient = 7;
    private const int OtherClient = 8;
    private const int OrderId = 1001;

    private readonly ClientPortalApiFactory _factory;

    public OrderTests(ClientPortalApiFactory factory)
    {
        _factory = factory;
        _factory.ResetFakes();
    }

    [Fact]
    public async Task Get_order_returns_the_service_result()
    {
        _factory.Orders.GetOrderById(OrderId).Returns(new OrderDTO.GetOrder { OrderId = OrderId, ClientId = OwnClient });
        using var client = _factory.CreateClientFor(OwnClient);

        using var response = await client.GetAsync($"/api/v1/orders/{OrderId}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        await _factory.Orders.Received(1).GetOrderById(OrderId);
    }

    [Fact]
    public async Task Update_order_of_another_client_returns_401_and_does_not_update()
    {
        _factory.Orders.GetOrderById(OrderId).Returns(new OrderDTO.GetOrder { OrderId = OrderId, ClientId = OtherClient });
        using var client = _factory.CreateClientFor(OwnClient);

        using var response = await client.PutAsync($"/api/v1/orders/{OrderId}", Json(ValidOrderUpdate()));

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        await _factory.Orders.DidNotReceiveWithAnyArgs().UpdateOrder(default, default!);
    }

    [Fact]
    public async Task Update_own_order_calls_the_service_and_returns_200()
    {
        _factory.Orders.GetOrderById(OrderId).Returns(new OrderDTO.GetOrder { OrderId = OrderId, ClientId = OwnClient });
        _factory.Orders.UpdateOrder(OrderId, Arg.Any<UpdateOrderDTO.UpdateOrder>())
            .Returns(new OrderDTO.GetOrder { OrderId = OrderId, ClientId = OwnClient });
        using var client = _factory.CreateClientFor(OwnClient);

        using var response = await client.PutAsync($"/api/v1/orders/{OrderId}", Json(ValidOrderUpdate()));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        await _factory.Orders.Received(1).UpdateOrder(OrderId, Arg.Is<UpdateOrderDTO.UpdateOrder>(u =>
            u.Carrier == "UPS" && u.CarrierReferenceNumber == "UPS.GND"));
    }

    [Fact]
    public async Task Update_order_with_a_charset_in_the_content_type_returns_400()
    {
        // Current behaviour (plan B4): only the exact string "application/json" is accepted.
        using var client = _factory.CreateClientFor(OwnClient);

        using var response = await client.PutAsync(
            $"/api/v1/orders/{OrderId}", Json(ValidOrderUpdate(), "application/json; charset=utf-8"));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Empty(_factory.Orders.ReceivedCalls());
    }

    [Fact]
    public async Task Order_event_takes_the_creator_from_the_token_and_the_order_id_from_the_route()
    {
        _factory.Orders.UpsertOrderEvent(Arg.Any<OrderDTO.PostOrderEvent>()).Returns(new OrderDTO.GetOrderEvent
        {
            Id = 1,
            OrderId = OrderId,
            CreatedDate = "2026-12-09",
            Creator = "alice",
        });
        using var client = _factory.CreateClientFor(OwnClient, username: "alice");

        using var response = await client.PostAsync($"/api/v1/orders/{OrderId}/event", Json(new
        {
            orderId = 999,
            type = (int)OrderEventType.Comment,
            message = "Customer called",
            creator = "someone-else",
        }));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        await _factory.Orders.Received(1).UpsertOrderEvent(Arg.Is<OrderDTO.PostOrderEvent>(e =>
            e.Creator == "alice" &&
            e.OrderId == OrderId &&
            e.EventType == OrderEventType.Comment &&
            e.EventMessage == "Customer called"));
    }

    [Fact]
    public async Task Hold_order_sends_the_callers_client_id_to_the_xml_api()
    {
        using var client = _factory.CreateClientFor(OwnClient);

        using var response = await client.PatchAsync(
            $"/api/v1/orders/{OrderId}/hold", Json(new { orderId = OrderId, authCode = "body-auth-code" }));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        await _factory.XmlOrders.Received(1).HoldOrder("7", Arg.Any<string>(), OrderId);
    }

    [Fact]
    public async Task Void_order_sends_the_callers_client_id_to_the_xml_api()
    {
        using var client = _factory.CreateClientFor(OwnClient);

        using var response = await client.PatchAsync(
            $"/api/v1/orders/{OrderId}/void", Json(new { orderId = OrderId, authCode = "body-auth-code" }));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        await _factory.XmlOrders.Received(1).VoidOrder("7", Arg.Any<string>(), OrderId);
    }

    [Fact]
    public async Task Xml_api_error_on_hold_is_not_a_success()
    {
        _factory.XmlOrders.HoldOrder(Arg.Any<string>(), Arg.Any<string>(), OrderId)
            .ThrowsAsync(new ArgumentException("Order is already shipped"));
        using var client = _factory.CreateClientFor(OwnClient);

        using var response = await client.PatchAsync(
            $"/api/v1/orders/{OrderId}/hold", Json(new { orderId = OrderId, authCode = "body-auth-code" }));

        Assert.False(response.IsSuccessStatusCode, $"Expected an error status, got {(int)response.StatusCode}.");
    }

    private static object ValidOrderUpdate() => new
    {
        carrier = "UPS",
        carrierReferenceNumber = "UPS.GND",
        shipPaymentType = "SENDER",
        declaredValue = 10.5m,
        requestSaturdayDelivery = false,
        requestSignatureConfirmation = false,
        avsOveride = false,
    };
}
