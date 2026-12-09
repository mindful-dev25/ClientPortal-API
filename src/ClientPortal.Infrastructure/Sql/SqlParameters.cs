using System.Collections;
using System.Data;
using ClientPortal.Application.Common.Paging;
using Microsoft.Data.SqlClient;

namespace ClientPortal.Infrastructure.Sql;

/// <summary>
/// Builds stored-procedure parameters. Like the legacy DbUtility helpers, a null value (and an empty
/// string) is left out, so the procedure's default applies. A SqlParameter can belong to one command only,
/// so build a new instance per call.
/// </summary>
public sealed class SqlParameters : IEnumerable<SqlParameter>
{
    private readonly List<SqlParameter> _parameters = new();

    public SqlParameters AddInt(string name, int? value) =>
        value.HasValue ? Add(new SqlParameter(name, SqlDbType.Int) { Value = value.Value }) : this;

    public SqlParameters AddDecimal(string name, decimal? value) =>
        value.HasValue ? Add(new SqlParameter(name, SqlDbType.Decimal) { Value = value.Value }) : this;

    public SqlParameters AddBool(string name, bool? value) =>
        value.HasValue ? Add(new SqlParameter(name, SqlDbType.Bit) { Value = value.Value }) : this;

    public SqlParameters AddDate(string name, DateTime? value) =>
        value.HasValue ? Add(new SqlParameter(name, SqlDbType.Date) { Value = value.Value }) : this;

    public SqlParameters AddString(string name, string? value, int size = 50) =>
        string.IsNullOrEmpty(value) ? this : Add(new SqlParameter(name, SqlDbType.VarChar, size) { Value = value });

    /// <summary>The grid procedures' paging and sorting parameters.</summary>
    public SqlParameters AddPaging(PageRequest page) =>
        AddInt("@page_number", page.Page)
            .AddInt("@page_size", page.PageSize)
            .AddString("@sort_by", page.SortBy)
            .AddString("@sort_direction", page.SortDirection);

    public SqlParameters Add(SqlParameter parameter)
    {
        _parameters.Add(parameter);
        return this;
    }

    public IEnumerator<SqlParameter> GetEnumerator() => _parameters.GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
