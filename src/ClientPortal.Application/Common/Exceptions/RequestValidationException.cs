namespace ClientPortal.Application.Common.Exceptions;

/// <summary>
/// The request is invalid. HTTP 400. <see cref="Errors"/> lists the problems per field.
/// Named so that it does not clash with System.ComponentModel.DataAnnotations.ValidationException.
/// </summary>
public sealed class RequestValidationException : AppException
{
    public RequestValidationException(string message)
        : base(message)
    {
        Errors = new Dictionary<string, string[]>();
    }

    public RequestValidationException(string field, string error)
        : this(new Dictionary<string, string[]> { [field] = new[] { error } })
    {
    }

    public RequestValidationException(IReadOnlyDictionary<string, string[]> errors)
        : base("One or more validation errors occurred.")
    {
        Errors = errors;
    }

    /// <summary>Error messages per field (query or body name, as the caller sent it).</summary>
    public IReadOnlyDictionary<string, string[]> Errors { get; }
}
