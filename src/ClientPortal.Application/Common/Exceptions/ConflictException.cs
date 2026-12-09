namespace ClientPortal.Application.Common.Exceptions;

/// <summary>The request conflicts with the current state, for example a duplicate. HTTP 409.</summary>
public sealed class ConflictException : AppException
{
    public ConflictException(string message)
        : base(message)
    {
    }
}
