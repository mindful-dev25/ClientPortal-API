namespace ClientPortal.Application.Common.Exceptions;

/// <summary>The requested resource does not exist, or not for this client. HTTP 404.</summary>
public sealed class NotFoundException : AppException
{
    public NotFoundException(string message)
        : base(message)
    {
    }

    public NotFoundException(string resource, object key)
        : base($"{resource} {key} was not found.")
    {
    }
}
