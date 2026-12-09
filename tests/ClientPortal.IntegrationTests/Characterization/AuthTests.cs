using System.IdentityModel.Tokens.Jwt;
using System.Net;
using ClientPortal.IntegrationTests.Infrastructure;
using ClientPortal_API.Schemas.v1;
using static ClientPortal.IntegrationTests.Infrastructure.HttpTestExtensions;

namespace ClientPortal.IntegrationTests.Characterization;

/// <summary>
/// Login and refresh run against the real UserService and JWTService, backed by the EF in-memory provider.
/// </summary>
public sealed class AuthTests : IClassFixture<ClientPortalApiFactory>
{
    internal const string Password = "correct-horse-battery-staple";

    private readonly ClientPortalApiFactory _factory;

    public AuthTests(ClientPortalApiFactory factory)
    {
        _factory = factory;
        _factory.ResetFakes();
        _factory.SeedUsers(User(id: 1, login: "alice", clientId: 7));
    }

    internal static Auth.OwdUsers User(int id, string login, int clientId, bool isActive = true) => new()
    {
        id = id,
        login = login,
        password = Password,
        client_fkey = clientId,
        is_admin = false,
        is_client_admin = false,
        is_active = isActive,
        name = $"{login} name",
        email = $"{login}@example.com",
    };

    [Fact]
    public async Task Login_with_valid_credentials_returns_tokens_with_the_client_claims()
    {
        using var client = _factory.CreateClient();

        using var response = await client.PostAsync("/api/v1/auth", Json(new { username = "alice", password = Password }));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var json = await response.ReadJsonAsync();
        var token = json.GetProperty("token").GetString();
        var refreshToken = json.GetProperty("refreshToken").GetString();
        Assert.False(string.IsNullOrEmpty(token));
        Assert.False(string.IsNullOrEmpty(refreshToken));

        var jwt = new JwtSecurityTokenHandler().ReadJwtToken(token);
        Assert.Equal("alice", jwt.Claims.Single(c => c.Type == "username").Value);
        Assert.Equal("7", jwt.Claims.Single(c => c.Type == "client_id").Value);
        Assert.Equal("alice@example.com", jwt.Claims.Single(c => c.Type == "email").Value);
        Assert.Contains(jwt.Claims, c => c.Type == "wms_api_key");

        Assert.Equal(1, _factory.QueryDb(db => db.userRefreshToken.Count(t => t.UserName == "alice" && t.RefreshToken == refreshToken)));
    }

    [Fact]
    public async Task Token_from_login_is_accepted_by_protected_endpoints()
    {
        using var client = _factory.CreateClient();
        using var login = await client.PostAsync("/api/v1/auth", Json(new { username = "alice", password = Password }));
        var token = (await login.ReadJsonAsync()).GetProperty("token").GetString();
        client.DefaultRequestHeaders.Authorization = new("Bearer", token);

        using var response = await client.GetAsync("/api/v1/facilities");

        // Fake facility service returns null, which MVC writes as 204.
        Assert.True(response.IsSuccessStatusCode, $"Expected success, got {(int)response.StatusCode}.");
    }

    [Theory]
    [InlineData("alice", "wrong-password")]
    [InlineData("nobody", Password)]
    public async Task Login_with_invalid_credentials_returns_401(string username, string password)
    {
        using var client = _factory.CreateClient();

        using var response = await client.PostAsync("/api/v1/auth", Json(new { username, password }));

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Equal("AUTHORIZE_POST", (await response.ReadErrorAsync()).ErrorResponses[0].ErrorCode);
        Assert.Equal(0, _factory.QueryDb(db => db.userRefreshToken.Count()));
    }

    [Fact]
    public async Task Login_with_a_charset_in_the_content_type_returns_400()
    {
        // Current behaviour (plan B4).
        using var client = _factory.CreateClient();

        using var response = await client.PostAsync(
            "/api/v1/auth", Json(new { username = "alice", password = Password }, "application/json; charset=utf-8"));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Refresh_rotates_the_refresh_token()
    {
        using var client = _factory.CreateClient();
        var (token, refreshToken) = await LoginAsync(client);

        using var response = await client.PostAsync("/api/v1/refresh", Json(new { token, refreshToken }));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var json = await response.ReadJsonAsync();
        var newRefreshToken = json.GetProperty("refreshToken").GetString();
        Assert.False(string.IsNullOrEmpty(json.GetProperty("token").GetString()));
        Assert.NotEqual(refreshToken, newRefreshToken);

        Assert.Equal(0, _factory.QueryDb(db => db.userRefreshToken.Count(t => t.RefreshToken == refreshToken)));
        Assert.Equal(1, _factory.QueryDb(db => db.userRefreshToken.Count(t => t.RefreshToken == newRefreshToken)));
    }

    [Fact]
    public async Task Reusing_a_rotated_refresh_token_returns_401()
    {
        using var client = _factory.CreateClient();
        var (token, refreshToken) = await LoginAsync(client);
        using var first = await client.PostAsync("/api/v1/refresh", Json(new { token, refreshToken }));
        Assert.Equal(HttpStatusCode.OK, first.StatusCode);

        using var second = await client.PostAsync("/api/v1/refresh", Json(new { token, refreshToken }));

        Assert.Equal(HttpStatusCode.Unauthorized, second.StatusCode);
        Assert.Equal("REFRESH_POST", (await second.ReadErrorAsync()).ErrorResponses[0].ErrorCode);
    }

    [Fact]
    public async Task Refresh_with_an_unknown_refresh_token_returns_401()
    {
        using var client = _factory.CreateClient();
        var (token, _) = await LoginAsync(client);

        using var response = await client.PostAsync("/api/v1/refresh", Json(new { token, refreshToken = "not-a-real-refresh-token" }));

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    private static async Task<(string Token, string RefreshToken)> LoginAsync(HttpClient client)
    {
        using var response = await client.PostAsync("/api/v1/auth", Json(new { username = "alice", password = Password }));
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var json = await response.ReadJsonAsync();
        return (json.GetProperty("token").GetString()!, json.GetProperty("refreshToken").GetString()!);
    }
}
