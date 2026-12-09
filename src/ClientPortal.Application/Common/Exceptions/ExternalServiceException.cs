namespace ClientPortal.Application.Common.Exceptions;

/// <summary>
/// A system this API depends on (for example the OWD XML API) failed or did not answer. HTTP 502.
/// The message is generic; the cause is in <see cref="Exception.InnerException"/> and the logs.
/// </summary>
public sealed class ExternalServiceException : AppException
{
    public ExternalServiceException(string service, Exception? innerException = null)
        : base($"{service} is not available. Please try again later.", innerException)
    {
        Service = service;
    }

    /// <summary>Name of the failing service, for logs.</summary>
    public string Service { get; }
}
