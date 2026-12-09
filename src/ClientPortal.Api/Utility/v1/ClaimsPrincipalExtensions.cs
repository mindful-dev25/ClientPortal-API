using System.Globalization;
using System.Security.Claims;
using ClientPortal.Application.Common.Security;

namespace ClientPortal_API.Utility.v1;

/// <summary>
/// Reads the portal's custom claims from the access token. One place for the claim names,
/// instead of repeating <c>User.Claims.Where(c => c.Type == "client_id")...</c> in every action.
/// </summary>
public static class ClaimsPrincipalExtensions
{
    public const string ClientIdClaim = ClaimNames.ClientId;
    public const string UsernameClaim = ClaimNames.Username;
    public const string WmsApiKeyClaim = ClaimNames.WmsApiKey;

    public static string? GetClientId(this ClaimsPrincipal user) => user.FindFirst(ClientIdClaim)?.Value;

    public static string? GetUsername(this ClaimsPrincipal user) => user.FindFirst(UsernameClaim)?.Value;

    /// <summary>True when the token's client_id is exactly <paramref name="clientId"/>. No admin exception (decided 2026-12-09).</summary>
    public static bool BelongsToClient(this ClaimsPrincipal user, int clientId) =>
        user.GetClientId() == clientId.ToString(CultureInfo.InvariantCulture);

    /// <summary>Throws <see cref="UnauthorizedAccessException"/> unless the resource belongs to the caller's client.</summary>
    public static void EnsureBelongsToClient(this ClaimsPrincipal user, int clientId)
    {
        if (!user.BelongsToClient(clientId))
        {
            throw new UnauthorizedAccessException("You are not authorized to access this resource.");
        }
    }
}
