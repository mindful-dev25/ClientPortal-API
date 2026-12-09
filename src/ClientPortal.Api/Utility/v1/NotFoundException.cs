namespace ClientPortal_API.Utility.v1;

/// <summary>
/// The requested resource does not exist. Controllers map it to 404.
/// Replaces the old check on exception message text ("not found" / "does not exist"), plan item B9.
/// </summary>
public sealed class NotFoundException : Exception
{
    public NotFoundException(string message)
        : base(message)
    {
    }
}
