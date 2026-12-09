using System.ComponentModel.DataAnnotations;

namespace ClientPortal.Infrastructure.Options;

/// <summary>SQL Server connection, from <c>ConnectionStrings:OWDDB</c>. Checked when the app starts.</summary>
public sealed class DatabaseOptions
{
    public const string ConnectionStringName = "OWDDB";

    [Required(ErrorMessage = "ConnectionStrings:OWDDB is missing.")]
    public string ConnectionString { get; set; } = string.Empty;
}
