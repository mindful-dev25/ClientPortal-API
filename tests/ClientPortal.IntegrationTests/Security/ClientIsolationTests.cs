using System.Net;
using ClientPortal.IntegrationTests.Infrastructure;
using ClientPortal_API.DTOs.v1;
using ClientPortal_API.DTOs.v1.Asn;
using ClientPortal_API.DTOs.v1.Inventory;
using ClientPortal_API.DTOs.v1.Order;
using NSubstitute;
using static ClientPortal.IntegrationTests.Infrastructure.HttpTestExtensions;

namespace ClientPortal.IntegrationTests.Security;

/// <summary>
/// Plan S2: a logged-in client can only read or change its own resources.
/// Refusals are 401, matching the checks that already existed. Missing resources are 404 (plan B5).
/// </summary>
public sealed class ClientIsolationTests : IClassFixture<ClientPortalApiFactory>
{
    private const int OwnClient = 7;
    private const int OtherClient = 8;
    private const int OrderId = 1001;
    private const int AsnId = 501;
    private const int InventoryId = 301;

    private readonly ClientPortalApiFactory _factory;

    public ClientIsolationTests(ClientPortalApiFactory factory)
    {
        _factory = factory;
        _factory.ResetFakes();
    }

    // ---------- Grids ----------

    [Fact]
    public async Task Order_grid_of_another_client_is_refused()
    {
        _factory.OrderGrid.GetDataAsync(default, default!)
            .ReturnsForAnyArgs(new GridResult<GridDTO.GetOrder> { Items = new List<GridDTO.GetOrder> { new GridDTO.GetOrder() } });
        using var client = _factory.CreateClientFor(OwnClient);

        using var response = await client.GetAsync($"/api/client-portal/v1/orders/client/{OtherClient}?page=1&pageSize=10");

        response.AssertAccessDenied();
        Assert.Empty(_factory.OrderGrid.ReceivedCalls());
    }

    [Fact]
    public async Task Asn_grid_of_another_client_is_refused()
    {
        _factory.AsnGrid.GetDataAsync(default, default!)
            .ReturnsForAnyArgs(new GridResult<GridDTO.GetAsn> { Items = new List<GridDTO.GetAsn> { new GridDTO.GetAsn() } });
        using var client = _factory.CreateClientFor(OwnClient);

        using var response = await client.GetAsync($"/api/client-portal/v1/asn/client/{OtherClient}?page=1&pageSize=10");

        response.AssertAccessDenied();
        Assert.Empty(_factory.AsnGrid.ReceivedCalls());
    }

    [Fact]
    public async Task Client_id_zero_gets_no_cross_client_grid_access()
    {
        // Decided 2026-12-09: there is no admin exception for client_id 0.
        using var client = _factory.CreateClientFor(clientId: 0);

        using var orders = await client.GetAsync($"/api/client-portal/v1/orders/client/{OtherClient}?page=1&pageSize=10");
        using var asns = await client.GetAsync($"/api/client-portal/v1/asn/client/{OtherClient}?page=1&pageSize=10");

        orders.AssertAccessDenied();
        asns.AssertAccessDenied();
    }

    // ---------- Orders ----------

    [Fact]
    public async Task Order_of_another_client_is_not_returned()
    {
        _factory.Orders.GetOrderById(OrderId).Returns(new OrderDTO.GetOrder { OrderId = OrderId, ClientId = OtherClient });
        using var client = _factory.CreateClientFor(OwnClient);

        using var response = await client.GetAsync($"/api/v1/orders/{OrderId}");

        response.AssertAccessDenied();
        Assert.DoesNotContain("authCode", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task Missing_order_returns_404()
    {
        _factory.Orders.GetOrderById(OrderId).Returns(new OrderDTO.GetOrder());
        using var client = _factory.CreateClientFor(OwnClient);

        using var response = await client.GetAsync($"/api/v1/orders/{OrderId}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Order_of_another_client_cannot_be_unposted()
    {
        _factory.Orders.GetOrderById(OrderId).Returns(new OrderDTO.GetOrder { OrderId = OrderId, ClientId = OtherClient });
        using var client = _factory.CreateClientFor(OwnClient);

        using var response = await client.PatchAsync($"/api/v1/orders/{OrderId}/unpost", content: null);

        response.AssertAccessDenied();
        await _factory.Orders.DidNotReceiveWithAnyArgs().UnpostOrder(default);
    }

    [Fact]
    public async Task Own_order_can_be_unposted()
    {
        _factory.Orders.GetOrderById(OrderId).Returns(new OrderDTO.GetOrder { OrderId = OrderId, ClientId = OwnClient });
        using var client = _factory.CreateClientFor(OwnClient);

        using var response = await client.PatchAsync($"/api/v1/orders/{OrderId}/unpost", content: null);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        await _factory.Orders.Received(1).UnpostOrder(OrderId);
    }

    [Fact]
    public async Task Order_of_another_client_cannot_be_unheld()
    {
        _factory.Orders.GetOrderById(OrderId).Returns(new OrderDTO.GetOrder { OrderId = OrderId, ClientId = OtherClient });
        using var client = _factory.CreateClientFor(OwnClient);

        using var response = await client.PatchAsync($"/api/v1/orders/{OrderId}/alice/unhold", content: null);

        response.AssertAccessDenied();
        await _factory.Orders.DidNotReceiveWithAnyArgs().UnholdOrder(default, default!);
    }

    [Fact]
    public async Task Line_item_update_refuses_an_order_of_another_client_named_in_the_body()
    {
        _factory.Orders.GetOrderById(2002).Returns(new OrderDTO.GetOrder { OrderId = 2002, ClientId = OtherClient });
        using var client = _factory.CreateClientFor(OwnClient);

        using var response = await client.PutAsync($"/api/v1/orders/{OrderId}/line-items", Json(new
        {
            orderId = "2002",
            lineItems = Array.Empty<object>(),
        }));

        response.AssertAccessDenied();
        Assert.Empty(_factory.XmlOrders.ReceivedCalls());
    }

    [Fact]
    public async Task Line_item_update_of_own_order_calls_the_xml_api_and_returns_the_order()
    {
        _factory.Orders.GetOrderById(OrderId).Returns(new OrderDTO.GetOrder { OrderId = OrderId, ClientId = OwnClient });
        using var client = _factory.CreateClientFor(OwnClient);

        using var response = await client.PutAsync($"/api/v1/orders/{OrderId}/line-items", Json(new
        {
            orderId = OrderId.ToString(),
            lineItems = Array.Empty<object>(),
        }));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        await _factory.XmlOrders.Received(1).UpdateLineItems("7", TestTokens.WmsApiKey, OrderId, Arg.Any<List<UpdateOrderDTO.LineItemDTO>>());
    }

    // ---------- Inventory ----------

    [Fact]
    public async Task Inventory_of_another_client_cannot_be_deactivated()
    {
        _factory.Inventory.GetInventoryById(InventoryId).Returns(new InventoryDTO.GetInventory { InventoryID = InventoryId, ClientID = OtherClient });
        using var client = _factory.CreateClientFor(OwnClient);

        using var response = await client.PutAsync($"/api/v1/inventory/{InventoryId}/deactivate", content: null);

        response.AssertAccessDenied();
        await _factory.Inventory.DidNotReceiveWithAnyArgs().DeactivateInventoryById(default);
    }

    [Fact]
    public async Task Own_inventory_can_be_deactivated()
    {
        _factory.Inventory.GetInventoryById(InventoryId).Returns(new InventoryDTO.GetInventory { InventoryID = InventoryId, ClientID = OwnClient });
        using var client = _factory.CreateClientFor(OwnClient);

        using var response = await client.PutAsync($"/api/v1/inventory/{InventoryId}/deactivate", content: null);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        await _factory.Inventory.Received(1).DeactivateInventoryById(InventoryId);
    }

    [Fact]
    public async Task Missing_inventory_returns_404()
    {
        _factory.Inventory.GetInventoryById(InventoryId).Returns(new InventoryDTO.GetInventory());
        using var client = _factory.CreateClientFor(OwnClient);

        using var response = await client.GetAsync($"/api/v1/inventory/{InventoryId}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    // ---------- ASN ----------

    [Fact]
    public async Task Missing_asn_returns_404()
    {
        _factory.Asns.GetAsnById(999).Returns(new AsnDTO.GetAsn());
        using var client = _factory.CreateClientFor(OwnClient);

        using var response = await client.GetAsync("/api/v1/asn/999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Items_of_another_clients_asn_cannot_be_deleted()
    {
        _factory.Asns.GetAsnById(AsnId).Returns(new AsnDTO.GetAsn { ASNId = AsnId, ClientFKey = OtherClient });
        using var client = _factory.CreateClientFor(OwnClient);

        using var response = await client.DeleteAsync($"/api/v1/asn/{AsnId}/delete-items");

        response.AssertAccessDenied();
        await _factory.Asns.DidNotReceiveWithAnyArgs().DeleteAsnItems(default);
    }

    [Fact]
    public async Task Items_cannot_be_bulk_imported_into_another_clients_asn()
    {
        _factory.Asns.GetAsnById(AsnId).Returns(new AsnDTO.GetAsn { ASNId = AsnId, ClientFKey = OtherClient });
        using var client = _factory.CreateClientFor(OwnClient);

        using var response = await client.PostAsync($"/api/v1/asn/{AsnId}/bulk-import-asn-items", Json(new { details = "SKU-1,10" }));

        response.AssertAccessDenied();
        await _factory.Asns.DidNotReceiveWithAnyArgs().BulkImportAsnItems(default, default!);
    }

    [Fact]
    public async Task Item_that_is_not_on_the_asn_cannot_be_deleted()
    {
        // Own ASN, but item 77 belongs to some other ASN (possibly another client's).
        _factory.Asns.GetAsnById(AsnId).Returns(OwnAsnWithItems(10, 11));
        using var client = _factory.CreateClientFor(OwnClient);

        using var response = await client.DeleteAsync($"/api/v1/asn/{AsnId}/item/77");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        await _factory.Asns.DidNotReceiveWithAnyArgs().DeleteAsnItemAsync(default);
    }

    [Fact]
    public async Task Item_that_is_not_on_the_asn_cannot_be_updated()
    {
        _factory.Asns.GetAsnById(AsnId).Returns(OwnAsnWithItems(10, 11));
        using var client = _factory.CreateClientFor(OwnClient);

        using var response = await client.PutAsync($"/api/v1/asn/{AsnId}/item/77", Json(new { sku = "SKU-1", unit = 5 }));

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        await _factory.Asns.DidNotReceiveWithAnyArgs().UpsertAsnItemAsync(default!, default, default, default);
    }

    [Fact]
    public async Task Item_on_own_asn_can_be_deleted()
    {
        _factory.Asns.GetAsnById(AsnId).Returns(OwnAsnWithItems(10, 11));
        using var client = _factory.CreateClientFor(OwnClient);

        using var response = await client.DeleteAsync($"/api/v1/asn/{AsnId}/item/11");

        Assert.Equal(HttpStatusCode.Accepted, response.StatusCode);
        await _factory.Asns.Received(1).DeleteAsnItemAsync(11);
    }

    private static AsnDTO.GetAsn OwnAsnWithItems(params int[] itemIds) => new()
    {
        ASNId = AsnId,
        ClientFKey = OwnClient,
        items = itemIds.Select(id => new AsnDTO.AsnItem { Id = id }).ToList(),
    };
}
