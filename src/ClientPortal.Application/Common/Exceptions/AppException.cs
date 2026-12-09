namespace ClientPortal.Application.Common.Exceptions;

/// <summary>
/// Base class for expected errors that the caller can act on. The API maps each subclass to a fixed
/// HTTP status and returns its message to the caller, so the message must never contain internal details
/// (SQL text, server names, stack traces). Any other exception is an unexpected 500 and its message is hidden.
/// </summary>
public abstract class AppException : Exception
{
    protected AppException(string message, Exception? innerException = null)
        : base(message, innerException)
    {
    }
}
