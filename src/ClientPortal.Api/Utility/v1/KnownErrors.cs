namespace ClientPortal_API.Utility.v1;

/// <summary>
/// Turns error text from our own stored procedures (<c>@O_ErrorMessage</c>) and from the OWD XML API
/// into typed exceptions. The procedures report a missing row as "... does not exist ...", so that text
/// still means 404. But it is now recognised only here, for these two known sources, instead of on any
/// exception (plan item B9).
/// </summary>
public static class KnownErrors
{
    public static Exception FromStoredProcedure(string message) =>
        IsNotFound(message) ? new NotFoundException(message) : new InvalidOperationException(message);

    public static Exception FromXmlApi(string? message) =>
        IsNotFound(message) ? new NotFoundException(message!) : new ArgumentException(message);

    private static bool IsNotFound(string? message) =>
        message is not null &&
        (message.Contains("does not exist", StringComparison.OrdinalIgnoreCase) ||
         message.Contains("not found", StringComparison.OrdinalIgnoreCase));
}
