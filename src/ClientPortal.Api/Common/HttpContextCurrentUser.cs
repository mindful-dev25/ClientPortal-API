using System.Globalization;
using System.Security.Claims;
using ClientPortal.Application.Common.Security;

namespace ClientPortal.Api.Common;

/// <summary><see cref="ICurrentUser"/> read from the request's access token.</summary>
public sealed class HttpContextCurrentUser(IHttpContextAccessor accessor) : ICurrentUser
{
    private ClaimsPrincipal User => accessor.HttpContext?.User ?? new ClaimsPrincipal();

    public bool IsAuthenticated => User.Identity?.IsAuthenticated == true;

    public int ClientId =>
        int.TryParse(User.FindFirst(ClaimNames.ClientId)?.Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var clientId)
            ? clientId
            : throw new UnauthorizedAccessException("The access token has no valid client id.");

    public string Username =>
        User.FindFirst(ClaimNames.Username)?.Value is { Length: > 0 } username
            ? username
            : throw new UnauthorizedAccessException("The access token has no username.");

    public bool IsAdmin => bool.TryParse(User.FindFirst(ClaimNames.IsAdmin)?.Value, out var isAdmin) && isAdmin;
}
