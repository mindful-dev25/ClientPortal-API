namespace ClientPortal.Infrastructure.Sql;

/// <summary>
/// A procedure reported an error in <c>@O_ErrorMessage</c>. Unexpected, so the API returns 500
/// and hides the message; it is logged with the procedure name.
/// </summary>
public sealed class StoredProcedureException : Exception
{
    public StoredProcedureException(string procedure, int? errorNumber, string message)
        : base($"{procedure} failed ({errorNumber?.ToString() ?? "no error number"}): {message}")
    {
        Procedure = procedure;
        ErrorNumber = errorNumber;
    }

    public string Procedure { get; }

    public int? ErrorNumber { get; }
}
