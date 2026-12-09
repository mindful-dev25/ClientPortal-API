namespace ClientPortal.Infrastructure.Sql;

/// <summary>A stored procedure to run.</summary>
/// <param name="Name">Procedure name, for example <c>dbo.p_portal_asn_create_update</c>.</param>
/// <param name="Parameters">Input parameters, or null for none.</param>
/// <param name="UsesErrorOutputs">
/// True for procedures that declare the standard outputs (<c>@O_NewId</c>, <c>@O_ErrorNumber</c>,
/// <c>@O_ErrorSeverity</c>, <c>@O_ErrorState</c>, <c>@O_ErrorLine</c>, <c>@O_ErrorMessage</c>).
/// The executor adds them and throws if <c>@O_ErrorMessage</c> is set.
/// </param>
public sealed record StoredProcedureCall(string Name, SqlParameters? Parameters = null, bool UsesErrorOutputs = false);
