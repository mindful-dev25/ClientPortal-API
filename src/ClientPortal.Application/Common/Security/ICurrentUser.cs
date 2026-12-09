namespace ClientPortal.Application.Common.Security;

/// <summary>
/// The caller of the current request, from the access token. Services take the client id from here,
/// never from the route or the body.
/// </summary>
public interface ICurrentUser
{
    bool IsAuthenticated { get; }

    /// <summary>The caller's client. Throws <see cref="UnauthorizedAccessException"/> (401) if the token has none.</summary>
    int ClientId { get; }

    /// <summary>The caller's login, used as the audit user. Throws <see cref="UnauthorizedAccessException"/> (401) if missing.</summary>
    string Username { get; }

    bool IsAdmin { get; }
}
