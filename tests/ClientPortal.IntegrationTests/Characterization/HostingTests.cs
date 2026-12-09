using System.Net;
using ClientPortal.IntegrationTests.Infrastructure;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;

namespace ClientPortal.IntegrationTests.Characterization;

/// <summary>Phase 2 hosting changes: health endpoint and the configurable public path base.</summary>
public sealed class HostingTests : IClassFixture<ClientPortalApiFactory>
{
    private readonly ClientPortalApiFactory _factory;

    public HostingTests(ClientPortalApiFactory factory)
    {
        _factory = factory;
        _factory.ResetFakes();
    }

    [Fact]
    public async Task Liveness_endpoint_needs_no_token()
    {
        using var client = _factory.CreateClient();

        using var response = await client.GetAsync("/health");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("Healthy", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task Without_a_path_base_swagger_lists_no_server_override()
    {
        using var client = _factory.CreateClient();

        using var response = await client.GetAsync("/swagger/v1/swagger.json");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.DoesNotContain("\"servers\"", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task With_a_public_path_base_swagger_points_at_it_and_routes_are_unchanged()
    {
        // Production sets PublicPathBase=/api (appsettings.Production.json): nginx serves the API under /api.
        using var withPathBase = _factory.WithWebHostBuilder(builder => builder.ConfigureAppConfiguration((_, config) =>
            config.AddInMemoryCollection(new Dictionary<string, string?> { ["PublicPathBase"] = "/api" })));
        using var client = withPathBase.CreateClient();

        using var swagger = await client.GetAsync("/swagger/v1/swagger.json");
        using var route = await client.GetAsync("/api/v1/widgets/todays-orders/7");

        Assert.Equal(HttpStatusCode.OK, swagger.StatusCode);
        Assert.Contains("http://localhost/api", await swagger.Content.ReadAsStringAsync());
        // The API's own /api/v1 routes still match (no token, so 401 rather than 404).
        Assert.Equal(HttpStatusCode.Unauthorized, route.StatusCode);
    }
}
