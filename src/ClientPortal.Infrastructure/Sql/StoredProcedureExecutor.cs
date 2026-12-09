using System.Data;
using System.Text.Json;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;

namespace ClientPortal.Infrastructure.Sql;

internal sealed class StoredProcedureExecutor(ISqlConnectionFactory connections, ILogger<StoredProcedureExecutor> log)
    : IStoredProcedureExecutor
{
    private static readonly JsonSerializerOptions DefaultJsonOptions = new();

    public async Task<T?> QueryJsonAsync<T>(StoredProcedureCall call, JsonSerializerOptions? jsonOptions = null, CancellationToken cancellationToken = default)
    {
        await using var connection = connections.Create();
        await using var command = CreateCommand(connection, call);
        await connection.OpenAsync(cancellationToken);

        var chunks = new List<string?>();
        await using (var reader = await command.ExecuteReaderAsync(cancellationToken))
        {
            while (await reader.ReadAsync(cancellationToken))
            {
                chunks.Add(reader.IsDBNull(0) ? null : reader.GetValue(0).ToString());
            }
        }

        // Output parameters are only populated once the reader is closed.
        ThrowIfFailed(call, command);

        var json = JsonResult.Concatenate(chunks);
        log.LogDebug("{Procedure} returned {Rows} rows ({Length} characters of JSON)", call.Name, chunks.Count, json.Length);

        return json.Length == 0 ? default : JsonSerializer.Deserialize<T>(json, jsonOptions ?? DefaultJsonOptions);
    }

    public async Task<StoredProcedureOutputs> ExecuteAsync(StoredProcedureCall call, CancellationToken cancellationToken = default)
    {
        await using var connection = connections.Create();
        await using var command = CreateCommand(connection, call);
        await connection.OpenAsync(cancellationToken);

        await command.ExecuteNonQueryAsync(cancellationToken);
        log.LogDebug("{Procedure} executed", call.Name);

        return ThrowIfFailed(call, command);
    }

    private static SqlCommand CreateCommand(SqlConnection connection, StoredProcedureCall call)
    {
        var command = connection.CreateCommand();
        command.CommandText = call.Name;
        command.CommandType = CommandType.StoredProcedure;

        foreach (var parameter in call.Parameters ?? Enumerable.Empty<SqlParameter>())
        {
            command.Parameters.Add(parameter);
        }

        if (call.UsesErrorOutputs)
        {
            foreach (var parameter in StoredProcedureErrors.CreateOutputParameters())
            {
                command.Parameters.Add(parameter);
            }
        }

        return command;
    }

    private static StoredProcedureOutputs ThrowIfFailed(StoredProcedureCall call, SqlCommand command)
    {
        if (!call.UsesErrorOutputs)
        {
            return StoredProcedureOutputs.None;
        }

        var outputs = StoredProcedureErrors.Read(command.Parameters);
        StoredProcedureErrors.ThrowIfFailed(call.Name, outputs);
        return outputs;
    }
}
