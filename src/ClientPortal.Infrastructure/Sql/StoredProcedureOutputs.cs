namespace ClientPortal.Infrastructure.Sql;

/// <summary>The standard output parameters, after the procedure ran.</summary>
public sealed record StoredProcedureOutputs(string? NewId, int? ErrorNumber, string? ErrorMessage)
{
    public static readonly StoredProcedureOutputs None = new(null, null, null);
}
