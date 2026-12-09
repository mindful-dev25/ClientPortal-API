using System.Text;

namespace ClientPortal.Infrastructure.Sql;

/// <summary>
/// SQL Server returns a <c>FOR JSON</c> result split over several rows of about 2 KB each.
/// The full document is the first column of every row, in order.
/// </summary>
internal static class JsonResult
{
    public static string Concatenate(IEnumerable<string?> chunks)
    {
        var builder = new StringBuilder();

        foreach (var chunk in chunks)
        {
            builder.Append(chunk);
        }

        return builder.ToString();
    }
}
