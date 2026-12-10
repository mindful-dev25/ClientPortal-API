namespace ClientPortal.Application.Common.Exceptions;

/// <summary>
/// The route names a client that is not the caller's own. <b>401</b>, not 403: that is what every v1
/// endpoint returned and the frontend expects (decided in Phase 1). A v2 API can map it to 403.
/// </summary>
public sealed class ClientAccessDeniedException : AppException
{
    public ClientAccessDeniedException(int clientId)
        : base($"You are not authorized to view this resource. Client Id: {clientId}")
    {
        ClientId = clientId;
    }

    public int ClientId { get; }
}
