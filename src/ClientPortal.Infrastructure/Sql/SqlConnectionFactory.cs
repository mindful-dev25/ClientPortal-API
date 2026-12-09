using ClientPortal.Infrastructure.Options;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;

namespace ClientPortal.Infrastructure.Sql;

internal sealed class SqlConnectionFactory(IOptions<DatabaseOptions> options) : ISqlConnectionFactory
{
    public SqlConnection Create() => new(options.Value.ConnectionString);
}
