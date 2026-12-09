using System.Text.Json;

namespace ClientPortal.Infrastructure.Sql;

/// <summary>
/// Runs stored procedures: one connection per call, cancellation passed through, the standard error
/// outputs turned into exceptions. Replaces the hand-written SqlConnection/DataTable/StringBuilder blocks.
/// </summary>
public interface IStoredProcedureExecutor
{
    /// <summary>
    /// Runs a procedure that returns <c>FOR JSON</c> output and deserializes it. Returns default when the
    /// procedure returns no rows. <paramref name="jsonOptions"/> defaults to System.Text.Json's defaults
    /// (case-sensitive), which is what the legacy services used.
    /// </summary>
    Task<T?> QueryJsonAsync<T>(StoredProcedureCall call, JsonSerializerOptions? jsonOptions = null, CancellationToken cancellationToken = default);

    /// <summary>Runs a procedure that returns no rows, and returns its standard outputs.</summary>
    Task<StoredProcedureOutputs> ExecuteAsync(StoredProcedureCall call, CancellationToken cancellationToken = default);
}
