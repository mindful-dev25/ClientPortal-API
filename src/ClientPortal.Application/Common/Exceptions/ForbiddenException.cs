namespace ClientPortal.Application.Common.Exceptions;

/// <summary>The caller is authenticated but may not use this resource (for example another client's data). HTTP 403.</summary>
public sealed class ForbiddenException : AppException
{
    public ForbiddenException(string message = "You are not allowed to access this resource.")
        : base(message)
    {
    }
}
