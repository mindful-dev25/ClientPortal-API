using ClientPortal.Application.Common.Exceptions;

namespace ClientPortal.Application.Common.Paging;

/// <summary>Which page of a grid to return, and how to sort it.</summary>
public sealed record PageRequest(int Page, int PageSize, string? SortBy = null, string? SortDirection = null)
{
    public const int MaxPageSize = 100;

    /// <summary>
    /// Checks paging and sorting together and throws one <see cref="RequestValidationException"/> (400)
    /// listing every problem. Returns this request so it can be used inline.
    /// </summary>
    public PageRequest EnsureValid(SortWhitelist sortWhitelist)
    {
        var errors = new Dictionary<string, List<string>>();

        void Add(string field, string message)
        {
            if (!errors.TryGetValue(field, out var list))
            {
                errors[field] = list = new List<string>();
            }

            list.Add(message);
        }

        if (Page < 1)
        {
            Add("page", "Page must be 1 or more.");
        }

        if (PageSize is < 1 or > MaxPageSize)
        {
            Add("pageSize", $"Page Size must be between 1 and {MaxPageSize}.");
        }

        foreach (var (field, message) in sortWhitelist.Validate(SortBy, SortDirection))
        {
            Add(field, message);
        }

        if (errors.Count > 0)
        {
            throw new RequestValidationException(errors.ToDictionary(e => e.Key, e => e.Value.ToArray()));
        }

        return this;
    }
}
