namespace ClientPortal.Application.Common.Paging;

/// <summary>
/// The fields a grid may be sorted by. Sort values reach the stored procedures, so only listed
/// field names (exact match) and "asc" / "desc" (any case) are accepted.
/// </summary>
public sealed class SortWhitelist
{
    private static readonly string[] Directions = { "asc", "desc" };

    private readonly string[] _fields;

    public SortWhitelist(params string[] fields) => _fields = fields;

    public IReadOnlyList<string> Fields => _fields;

    /// <summary>Errors per query parameter name; empty when both values are acceptable or absent.</summary>
    public IEnumerable<KeyValuePair<string, string>> Validate(string? sortBy, string? sortDirection)
    {
        if (!string.IsNullOrEmpty(sortBy) && !_fields.Contains(sortBy, StringComparer.Ordinal))
        {
            yield return new("sortBy", $"Sort By must be one of: {string.Join(", ", _fields)}.");
        }

        if (!string.IsNullOrEmpty(sortDirection) && !Directions.Contains(sortDirection, StringComparer.OrdinalIgnoreCase))
        {
            yield return new("sortDirection", "Sort Direction must be asc or desc.");
        }
    }
}
