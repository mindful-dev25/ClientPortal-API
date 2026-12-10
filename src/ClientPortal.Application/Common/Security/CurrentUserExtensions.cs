using ClientPortal.Application.Common.Exceptions;

namespace ClientPortal.Application.Common.Security;

public static class CurrentUserExtensions
{
    /// <summary>
    /// For routes that still carry a client id: it must be the caller's own. There is no admin or
    /// client_id 0 exception (decided in Phase 1). Throws <see cref="ClientAccessDeniedException"/> (401, as v1).
    /// A token without a client id throws <see cref="UnauthorizedAccessException"/> (401).
    /// </summary>
    public static void EnsureCanAccessClient(this ICurrentUser user, int clientId)
    {
        if (user.ClientId != clientId)
        {
            throw new ClientAccessDeniedException(clientId);
        }
    }
}
