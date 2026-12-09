using System.Net;
using ClientPortal.IntegrationTests.Infrastructure;
using Microsoft.AspNetCore.Mvc.ActionConstraints;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.Extensions.DependencyInjection;

namespace ClientPortal.IntegrationTests.Characterization;

/// <summary>
/// Pins the list of routes and verbs the API exposes, and that every route except login
/// and refresh needs a bearer token. A refactor that renames, drops or adds a route fails here.
/// </summary>
public sealed class ApiSurfaceTests : IClassFixture<ClientPortalApiFactory>
{
    private readonly ClientPortalApiFactory _factory;

    public ApiSurfaceTests(ClientPortalApiFactory factory)
    {
        _factory = factory;
        _factory.ResetFakes();
    }

    private static readonly string[] ExpectedRoutes =
    {
        // Auth
        "POST api/v1/auth",
        "POST api/v1/refresh",

        // ASN
        "POST api/v1/asn",
        "GET api/v1/asn/{id}",
        "PUT api/v1/asn/{id}",
        "PATCH api/v1/asn/{id}/deactivate",
        "POST api/v1/asn/{id}/item",
        "PUT api/v1/asn/{id}/item/{itemId}",
        "DELETE api/v1/asn/{id}/item/{itemId}",
        "DELETE api/v1/asn/{id}/delete-items",
        "POST api/v1/asn/{id}/bulk-import-asn-items",
        "POST api/v1/asn/{id}/clone",

        // Grids
        "GET api/client-portal/v1/asn/client/{clientId:int}",
        "GET api/client-portal/v1/inventory/client/{client_id}",
        "GET api/client-portal/v1/orders/client/{client_id}",

        // Dashboard
        "GET api/v1/dashboard/client/{client_id}",
        "GET api/v1/dashboard/sales-orders/{client_id}",
        "GET api/v1/dashboard/asn-inventory/{client_id}",
        "GET api/v1/dashboard/returns/{client_id}",

        // Facilities and ship methods
        "GET api/v1/facilities",
        "GET api/v1/shipmethodlists/getshippingmethods",

        // Inventory
        "GET api/v1/inventory/{inventoryId}",
        "PUT api/v1/inventory/{inventoryId}/deactivate",
        "PUT api/v1/inventory/{inventorySku}/sku-update",

        // Orders
        "GET api/v1/orders/{orderId}",
        "PUT api/v1/orders/{orderId}",
        "PATCH api/v1/orders/{orderId}/unpost",
        "PATCH api/v1/orders/{orderId}/{creator}/unhold",
        "POST api/v1/orders/{orderId}/event",
        "PATCH api/v1/orders/{orderId}/hold",
        "PATCH api/v1/orders/{orderId}/void",
        "PUT api/v1/orders/{orderId}/line-items",

        // Widgets
        "GET api/v1/widgets/todays-orders/{client_id}",
        "GET api/v1/widgets/shipped-orders/{client_id}",
        "GET api/v1/widgets/sales-orders-by-channel/{client_id}",
        "GET api/v1/widgets/top-selling-items/{client_id}",
        "GET api/v1/widgets/sales-orders-by-ship-method/{client_id}",
        "GET api/v1/widgets/promises-met/{client_id}",
        "GET api/v1/widgets/asn/{client_id}",
        "GET api/v1/widgets/receives/{client_id}",
        "GET api/v1/widgets/inventory/{client_id}",
    };

    [Fact]
    public void Exposes_exactly_the_known_routes()
    {
        var provider = _factory.Services.GetRequiredService<IActionDescriptorCollectionProvider>();

        var actual = provider.ActionDescriptors.Items
            .SelectMany(action =>
            {
                var template = (action.AttributeRouteInfo?.Template ?? "<conventional>").Trim('/');
                var methods = action.ActionConstraints?
                    .OfType<HttpMethodActionConstraint>()
                    .SelectMany(c => c.HttpMethods)
                    .ToArray() ?? Array.Empty<string>();
                return methods.Length == 0
                    ? new[] { $"ANY {template}" }
                    : methods.Select(m => $"{m} {template}");
            })
            .Select(Normalize)
            .OrderBy(r => r, StringComparer.Ordinal)
            .ToArray();

        var expected = ExpectedRoutes.Select(Normalize).OrderBy(r => r, StringComparer.Ordinal).ToArray();

        var missing = expected.Except(actual).ToArray();
        var unexpected = actual.Except(expected).ToArray();

        Assert.True(
            missing.Length == 0 && unexpected.Length == 0,
            $"Route table changed.{Environment.NewLine}" +
            $"Missing:{Environment.NewLine}  {string.Join(Environment.NewLine + "  ", missing)}{Environment.NewLine}" +
            $"Unexpected:{Environment.NewLine}  {string.Join(Environment.NewLine + "  ", unexpected)}");
    }

    public static TheoryData<string, string> ProtectedEndpoints() => new()
    {
        { "POST", "/api/v1/asn" },
        { "GET", "/api/v1/asn/1" },
        { "PUT", "/api/v1/asn/1" },
        { "PATCH", "/api/v1/asn/1/deactivate" },
        { "POST", "/api/v1/asn/1/item" },
        { "PUT", "/api/v1/asn/1/item/2" },
        { "DELETE", "/api/v1/asn/1/item/2" },
        { "DELETE", "/api/v1/asn/1/delete-items" },
        { "POST", "/api/v1/asn/1/bulk-import-asn-items" },
        { "POST", "/api/v1/asn/1/clone" },
        { "GET", "/api/client-portal/v1/asn/client/1?page=1&pageSize=10" },
        { "GET", "/api/client-portal/v1/inventory/client/1?page=1&pageSize=10" },
        { "GET", "/api/client-portal/v1/orders/client/1?page=1&pageSize=10" },
        { "GET", "/api/v1/dashboard/client/1" },
        { "GET", "/api/v1/dashboard/sales-orders/1" },
        { "GET", "/api/v1/dashboard/asn-inventory/1" },
        { "GET", "/api/v1/dashboard/returns/1" },
        { "GET", "/api/v1/facilities" },
        { "GET", "/api/v1/shipmethodlists/getshippingmethods" },
        { "GET", "/api/v1/inventory/1" },
        { "PUT", "/api/v1/inventory/1/deactivate" },
        { "PUT", "/api/v1/inventory/SKU-1/sku-update" },
        { "GET", "/api/v1/orders/1" },
        { "PUT", "/api/v1/orders/1" },
        { "PATCH", "/api/v1/orders/1/unpost" },
        { "PATCH", "/api/v1/orders/1/someone/unhold" },
        { "POST", "/api/v1/orders/1/event" },
        { "PATCH", "/api/v1/orders/1/hold" },
        { "PATCH", "/api/v1/orders/1/void" },
        { "PUT", "/api/v1/orders/1/line-items" },
        { "GET", "/api/v1/widgets/todays-orders/1" },
        { "GET", "/api/v1/widgets/shipped-orders/1" },
        { "GET", "/api/v1/widgets/sales-orders-by-channel/1" },
        { "GET", "/api/v1/widgets/top-selling-items/1" },
        { "GET", "/api/v1/widgets/sales-orders-by-ship-method/1" },
        { "GET", "/api/v1/widgets/promises-met/1" },
        { "GET", "/api/v1/widgets/asn/1" },
        { "GET", "/api/v1/widgets/receives/1" },
        { "GET", "/api/v1/widgets/inventory/1" },
    };

    [Theory]
    [MemberData(nameof(ProtectedEndpoints))]
    public async Task Protected_endpoint_without_token_returns_401(string method, string url)
    {
        using var client = _factory.CreateClient();
        using var request = new HttpRequestMessage(new HttpMethod(method), url);

        using var response = await client.SendAsync(request);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Theory]
    [MemberData(nameof(ProtectedEndpoints))]
    public async Task Protected_endpoint_with_expired_token_returns_401(string method, string url)
    {
        using var client = _factory.CreateClient();
        using var request = new HttpRequestMessage(new HttpMethod(method), url);
        request.Headers.Authorization = new("Bearer", TestTokens.For(clientId: 1, expiresUtc: DateTime.UtcNow.AddHours(-1)));

        using var response = await client.SendAsync(request);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    private static string Normalize(string route) => route.ToLowerInvariant();
}
