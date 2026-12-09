using System.Net;
using ClientPortal.IntegrationTests.Characterization;
using ClientPortal.IntegrationTests.Infrastructure;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using static ClientPortal.IntegrationTests.Infrastructure.HttpTestExtensions;

namespace ClientPortal.IntegrationTests.Security;

/// <summary>Plan S8 (rate limiting), S9 (inactive users) and invalid refresh tokens.</summary>
public sealed class AuthHardeningTests : IClassFixture<ClientPortalApiFactory>
{
    private readonly ClientPortalApiFactory _factory;

    public AuthHardeningTests(ClientPortalApiFactory factory)
    {
        _factory = factory;
        _factory.ResetFakes();
        _factory.SeedUsers(
            AuthTests.User(id: 1, login: "alice", clientId: 7),
            AuthTests.User(id: 2, login: "inactive", clientId: 7, isActive: false));
    }

    [Fact]
    public async Task Inactive_user_cannot_log_in()
    {
        using var client = _factory.CreateClient();

        using var response = await client.PostAsync("/api/v1/auth", Json(new { username = "inactive", password = AuthTests.Password }));

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task User_deactivated_after_login_cannot_refresh()
    {
        using var client = _factory.CreateClient();
        using var login = await client.PostAsync("/api/v1/auth", Json(new { username = "alice", password = AuthTests.Password }));
        Assert.Equal(HttpStatusCode.OK, login.StatusCode);
        var json = await login.ReadJsonAsync();

        _factory.SeedUsers(AuthTests.User(id: 1, login: "alice", clientId: 7, isActive: false));

        using var response = await client.PostAsync("/api/v1/refresh", Json(new
        {
            token = json.GetProperty("token").GetString(),
            refreshToken = json.GetProperty("refreshToken").GetString(),
        }));

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Refresh_with_a_malformed_access_token_returns_401_not_500()
    {
        using var client = _factory.CreateClient();

        using var response = await client.PostAsync("/api/v1/refresh", Json(new { token = "not-a-jwt", refreshToken = "anything" }));

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Login_attempts_over_the_limit_get_429()
    {
        // A separate host with a low limit, so other tests are not throttled.
        using var limited = _factory.WithWebHostBuilder(builder => builder.ConfigureAppConfiguration((_, config) =>
            config.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["RateLimiting:Auth:PermitLimit"] = "2",
                ["RateLimiting:Auth:WindowSeconds"] = "3600",
            })));
        using var client = limited.CreateClient();

        var statuses = new List<HttpStatusCode>();
        for (var attempt = 0; attempt < 3; attempt++)
        {
            using var response = await client.PostAsync("/api/v1/auth", Json(new { username = "alice", password = "wrong" }));
            statuses.Add(response.StatusCode);
        }

        Assert.Equal(new[] { HttpStatusCode.Unauthorized, HttpStatusCode.Unauthorized, HttpStatusCode.TooManyRequests }, statuses);
    }
}
