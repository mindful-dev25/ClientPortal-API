using Microsoft.Data.SqlClient;

namespace ClientPortal.Infrastructure.Sql;

/// <summary>Creates (unopened) connections to the OWD database.</summary>
public interface ISqlConnectionFactory
{
    SqlConnection Create();
}
