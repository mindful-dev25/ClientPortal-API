using System.Net;
using ClientPortal.IntegrationTests.Characterization;
using ClientPortal.IntegrationTests.Infrastructure;
using ClientPortal_API.DTOs.v1;
using ClientPortal_API.DTOs.v1.Asn;
using ClientPortal_API.DTOs.v1.Inventory;
using ClientPortal_API.DTOs.v1.Order;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using static ClientPortal.IntegrationTests.Infrastructure.HttpTestExtensions;

namespace ClientPortal.IntegrationTests.KnownIssues;

/// <summary>
/// Intended behaviour for problems listed in docs/REFACTORING_PLAN.md §2.
/// Each test is skipped with the plan item in the reason. In the PR that fixes an item, remove the
/// Skip and delete or update any characterization test that pinned the old behaviour.
/// </summary>
public sealed class KnownIssueTests : IClassFixture<ClientPortalApiFactory>
{
    private const int OwnClient = 7;
    private const int OtherClient = 8;

    private readonly ClientPortalApiFactory _factory;

    public KnownIssueTests(ClientPortalApiFactory factory)
    {
        _factory = factory;
        _factory.ResetFakes();
        _factory.SeedUsers(
            AuthTests.User(id: 1, login: "alice", clientId: OwnClient),
            AuthTests.User(id: 2, login: "inactive.bob", clientId: OwnClient, isActive: false));
    }

    // ---------- S2: client isolation ----------

    [Fact(Skip = KnownIssue.S2_TenantIsolation)]
    public async Task S2_order_grid_of_another_client_is_refused()
    {
        _factory.OrderGrid.GetDataAsync(default, default!).ReturnsForAnyArgs(new GridResult<GridDTO.GetOrder> { Items = new List<GridDTO.GetOrder> { new GridDTO.GetOrder() } });
        using var client = _factory.CreateClientFor(OwnClient);

        using var response = await client.GetAsync($"/api/client-portal/v1/orders/client/{OtherClient}?page=1&pageSize=10");

        response.AssertAccessDenied();
        await _factory.OrderGrid.DidNotReceive().GetDataAsync(OtherClient, Arg.Any<GridDTO.GetOrderGridSearchParameters>());
    }

    [Fact(Skip = KnownIssue.S2_TenantIsolation)]
    public async Task S2_asn_grid_of_another_client_is_refused()
    {
        _factory.AsnGrid.GetDataAsync(default, default!).ReturnsForAnyArgs(new GridResult<GridDTO.GetAsn> { Items = new List<GridDTO.GetAsn> { new GridDTO.GetAsn() } });
        using var client = _factory.CreateClientFor(OwnClient);

        using var response = await client.GetAsync($"/api/client-portal/v1/asn/client/{OtherClient}?page=1&pageSize=10");

        response.AssertAccessDenied();
        await _factory.AsnGrid.DidNotReceive().GetDataAsync(OtherClient, Arg.Any<GridDTO.GetAsnGridSearchParameters>());
    }

    [Fact(Skip = KnownIssue.S2_TenantIsolation)]
    public async Task S2_order_of_another_client_is_not_returned()
    {
        _factory.Orders.GetOrderById(1001).Returns(new OrderDTO.GetOrder { OrderId = 1001, ClientId = OtherClient });
        using var client = _factory.CreateClientFor(OwnClient);

        using var response = await client.GetAsync("/api/v1/orders/1001");

        response.AssertAccessDenied();
    }

    [Fact(Skip = KnownIssue.S2_TenantIsolation)]
    public async Task S2_order_of_another_client_cannot_be_unposted()
    {
        _factory.Orders.GetOrderById(1001).Returns(new OrderDTO.GetOrder { OrderId = 1001, ClientId = OtherClient });
        using var client = _factory.CreateClientFor(OwnClient);

        using var response = await client.PatchAsync("/api/v1/orders/1001/unpost", content: null);

        response.AssertAccessDenied();
        await _factory.Orders.DidNotReceiveWithAnyArgs().UnpostOrder(default);
    }

    [Fact(Skip = KnownIssue.S2_TenantIsolation)]
    public async Task S2_order_of_another_client_cannot_be_unheld()
    {
        _factory.Orders.GetOrderById(1001).Returns(new OrderDTO.GetOrder { OrderId = 1001, ClientId = OtherClient });
        using var client = _factory.CreateClientFor(OwnClient);

        using var response = await client.PatchAsync("/api/v1/orders/1001/alice/unhold", content: null);

        response.AssertAccessDenied();
        await _factory.Orders.DidNotReceiveWithAnyArgs().UnholdOrder(default, default!);
    }

    [Fact(Skip = KnownIssue.S2_TenantIsolation)]
    public async Task S2_line_item_update_does_not_return_an_order_named_only_in_the_body()
    {
        // The action updates the route's order but then returns whichever order the body's "orderId" names.
        _factory.Orders.GetOrderById(1001).Returns(new OrderDTO.GetOrder { OrderId = 1001, ClientId = OwnClient });
        _factory.Orders.GetOrderById(2002).Returns(new OrderDTO.GetOrder { OrderId = 2002, ClientId = OtherClient });
        using var client = _factory.CreateClientFor(OwnClient);

        using var response = await client.PutAsync("/api/v1/orders/1001/line-items", Json(new
        {
            orderId = "2002",
            lineItems = Array.Empty<object>(),
        }));

        await _factory.Orders.DidNotReceive().GetOrderById(2002);
    }

    [Fact(Skip = KnownIssue.S2_TenantIsolation)]
    public async Task S2_inventory_of_another_client_cannot_be_deactivated()
    {
        _factory.Inventory.GetInventoryById(301).Returns(new InventoryDTO.GetInventory { InventoryID = 301, ClientID = OtherClient });
        using var client = _factory.CreateClientFor(OwnClient);

        using var response = await client.PutAsync("/api/v1/inventory/301/deactivate", content: null);

        response.AssertAccessDenied();
        await _factory.Inventory.DidNotReceiveWithAnyArgs().DeactivateInventoryById(default);
    }

    [Fact(Skip = KnownIssue.S2_TenantIsolation)]
    public async Task S2_items_of_another_clients_asn_cannot_be_deleted()
    {
        _factory.Asns.GetAsnById(501).Returns(new AsnDTO.GetAsn { ASNId = 501, ClientFKey = OtherClient });
        using var client = _factory.CreateClientFor(OwnClient);

        using var response = await client.DeleteAsync("/api/v1/asn/501/delete-items");

        response.AssertAccessDenied();
        await _factory.Asns.DidNotReceiveWithAnyArgs().DeleteAsnItems(default);
    }

    [Fact(Skip = KnownIssue.S2_TenantIsolation)]
    public async Task S2_items_cannot_be_bulk_imported_into_another_clients_asn()
    {
        _factory.Asns.GetAsnById(501).Returns(new AsnDTO.GetAsn { ASNId = 501, ClientFKey = OtherClient });
        using var client = _factory.CreateClientFor(OwnClient);

        using var response = await client.PostAsync("/api/v1/asn/501/bulk-import-asn-items", Json(new { details = "SKU-1,10" }));

        response.AssertAccessDenied();
        await _factory.Asns.DidNotReceiveWithAnyArgs().BulkImportAsnItems(default, default!);
    }

    // ---------- S4: internal errors leak ----------

    [Fact(Skip = KnownIssue.S4_ErrorLeak)]
    public async Task S4_unexpected_errors_do_not_expose_the_exception_message()
    {
        _factory.Widgets.GetTodaysOrdersWidget(OwnClient)
            .ThrowsAsync(new InvalidOperationException("Login failed for user 'sa'. Server=prod-sql-01"));
        using var client = _factory.CreateClientFor(OwnClient);

        using var response = await client.GetAsync($"/api/v1/widgets/todays-orders/{OwnClient}");

        Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
        var body = await response.Content.ReadAsStringAsync();
        Assert.DoesNotContain("prod-sql-01", body);
        Assert.DoesNotContain("Login failed", body);
    }

    // ---------- S7: spoofable audit user ----------

    [Fact(Skip = KnownIssue.S7_SpoofableCreator)]
    public async Task S7_unhold_records_the_authenticated_user_not_the_route_value()
    {
        _factory.Orders.GetOrderById(1001).Returns(new OrderDTO.GetOrder { OrderId = 1001, ClientId = OwnClient });
        using var client = _factory.CreateClientFor(OwnClient, username: "alice");

        using var response = await client.PatchAsync("/api/v1/orders/1001/mallory/unhold", content: null);

        await _factory.Orders.DidNotReceive().UnholdOrder(1001, "mallory");
    }

    // ---------- S9: inactive users ----------

    [Fact(Skip = KnownIssue.S9_InactiveUsers)]
    public async Task S9_inactive_user_cannot_log_in()
    {
        using var client = _factory.CreateClient();

        using var response = await client.PostAsync("/api/v1/auth", Json(new { username = "inactive.bob", password = AuthTests.Password }));

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    // ---------- Bugs ----------

    [Fact(Skip = KnownIssue.B3_IsVoidBinding)]
    public async Task B3_isVoid_query_parameter_filters_void_orders()
    {
        _factory.OrderGrid.GetDataAsync(default, default!).ReturnsForAnyArgs(new GridResult<GridDTO.GetOrder> { Items = new List<GridDTO.GetOrder> { new GridDTO.GetOrder() } });
        using var client = _factory.CreateClientFor(OwnClient);

        using var response = await client.GetAsync($"/api/client-portal/v1/orders/client/{OwnClient}?page=1&pageSize=10&isVoid=true");

        await _factory.OrderGrid.Received(1).GetDataAsync(OwnClient, Arg.Is<GridDTO.GetOrderGridSearchParameters>(p => p.IsVoid == true));
    }

    [Fact(Skip = KnownIssue.B4_ContentType)]
    public async Task B4_login_accepts_json_with_a_charset()
    {
        using var client = _factory.CreateClient();

        using var response = await client.PostAsync(
            "/api/v1/auth", Json(new { username = "alice", password = AuthTests.Password }, "application/json; charset=utf-8"));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact(Skip = KnownIssue.B5_NotFoundAs401)]
    public async Task B5_missing_asn_returns_404()
    {
        // The service returns an empty DTO (ClientFKey = 0) when the ASN does not exist.
        _factory.Asns.GetAsnById(999).Returns(new AsnDTO.GetAsn());
        using var client = _factory.CreateClientFor(OwnClient);

        using var response = await client.GetAsync("/api/v1/asn/999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact(Skip = KnownIssue.B9_NotFoundByMessage)]
    public async Task B9_status_code_does_not_depend_on_exception_message_text()
    {
        _factory.Widgets.GetTodaysOrdersWidget(OwnClient)
            .ThrowsAsync(new InvalidOperationException("Stored procedure dbo.p_x not found"));
        using var client = _factory.CreateClientFor(OwnClient);

        using var response = await client.GetAsync($"/api/v1/widgets/todays-orders/{OwnClient}");

        Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
    }
}
