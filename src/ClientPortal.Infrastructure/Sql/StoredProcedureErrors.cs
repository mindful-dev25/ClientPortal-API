using System.Data;
using ClientPortal.Application.Common.Exceptions;
using Microsoft.Data.SqlClient;

namespace ClientPortal.Infrastructure.Sql;

/// <summary>The standard output parameters and how their values become exceptions.</summary>
internal static class StoredProcedureErrors
{
    public const string NewId = "@O_NewId";
    public const string ErrorNumber = "@O_ErrorNumber";
    public const string ErrorSeverity = "@O_ErrorSeverity";
    public const string ErrorState = "@O_ErrorState";
    public const string ErrorLine = "@O_ErrorLine";
    public const string ErrorMessage = "@O_ErrorMessage";

    public static IEnumerable<SqlParameter> CreateOutputParameters()
    {
        yield return new SqlParameter(NewId, SqlDbType.VarChar, 64) { Direction = ParameterDirection.Output };
        yield return new SqlParameter(ErrorNumber, SqlDbType.Int) { Direction = ParameterDirection.Output };
        yield return new SqlParameter(ErrorSeverity, SqlDbType.Int) { Direction = ParameterDirection.Output };
        yield return new SqlParameter(ErrorState, SqlDbType.Int) { Direction = ParameterDirection.Output };
        yield return new SqlParameter(ErrorLine, SqlDbType.Int) { Direction = ParameterDirection.Output };
        yield return new SqlParameter(ErrorMessage, SqlDbType.NVarChar, 2048) { Direction = ParameterDirection.Output };
    }

    /// <summary>Reads the outputs. Only valid after the data reader is closed.</summary>
    public static StoredProcedureOutputs Read(SqlParameterCollection parameters) => new(
        AsString(parameters[NewId].Value),
        parameters[ErrorNumber].Value is int number ? number : null,
        AsString(parameters[ErrorMessage].Value));

    /// <summary>
    /// "does not exist" / "not found" in the message means a missing resource (404, as the legacy controllers
    /// returned); any other message is an unexpected <see cref="StoredProcedureException"/> (500).
    /// </summary>
    public static void ThrowIfFailed(string procedure, StoredProcedureOutputs outputs)
    {
        if (string.IsNullOrEmpty(outputs.ErrorMessage))
        {
            return;
        }

        if (IsNotFound(outputs.ErrorMessage))
        {
            throw new NotFoundException(outputs.ErrorMessage);
        }

        throw new StoredProcedureException(procedure, outputs.ErrorNumber, outputs.ErrorMessage);
    }

    public static bool IsNotFound(string message) =>
        message.Contains("does not exist", StringComparison.OrdinalIgnoreCase) ||
        message.Contains("not found", StringComparison.OrdinalIgnoreCase);

    private static string? AsString(object? value) => value is null or DBNull ? null : value.ToString();
}
