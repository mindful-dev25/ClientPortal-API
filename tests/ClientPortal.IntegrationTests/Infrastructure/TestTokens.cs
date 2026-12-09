using System.Globalization;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace ClientPortal.IntegrationTests.Infrastructure;

/// <summary>
/// Issues access tokens with the same claim names and signing setup the API's JWTService uses,
/// so tests can call protected endpoints as any client without going through /auth.
/// </summary>
public static class TestTokens
{
    public const string DefaultUsername = "test.user";
    public const string WmsApiKey = "test-wms-api-key";

    public static string For(int clientId, string username = DefaultUsername, DateTime? expiresUtc = null)
    {
        var expires = expiresUtc ?? DateTime.UtcNow.AddMinutes(30);

        var descriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(new[]
            {
                new Claim("username", username),
                new Claim("name", "Test User"),
                new Claim("client_id", clientId.ToString(CultureInfo.InvariantCulture)),
                new Claim("email", "test.user@example.com"),
                new Claim("is_admin", bool.FalseString),
                new Claim("wms_api_key", WmsApiKey),
            }),
            IssuedAt = expires.AddHours(-1),
            NotBefore = expires.AddHours(-1),
            Expires = expires,
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(ClientPortalApiFactory.JwtKey)),
                SecurityAlgorithms.HmacSha256Signature),
        };

        var handler = new JwtSecurityTokenHandler();
        return handler.WriteToken(handler.CreateToken(descriptor));
    }
}
