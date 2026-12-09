using System.Collections;

namespace ClientPortal.Application.Common.Paging;

/// <summary>Non-generic view of <see cref="PagedResult{T}"/>, for the API's pagination filter.</summary>
public interface IPagedResult
{
    IEnumerable Items { get; }

    int Count { get; }

    int CurrentPage { get; }

    int PageSize { get; }

    int TotalRows { get; }

    int TotalPages { get; }

    bool IsLastPage { get; }
}

/// <summary>One page of a grid. Replaces the legacy GridResult, whose paging numbers came from SQL.</summary>
public sealed record PagedResult<T>(IReadOnlyList<T> Items, int CurrentPage, int PageSize, int TotalRows) : IPagedResult
{
    public int TotalPages => PageSize <= 0 ? 0 : (int)Math.Ceiling(TotalRows / (double)PageSize);

    public bool IsLastPage => CurrentPage >= TotalPages;

    IEnumerable IPagedResult.Items => Items;

    int IPagedResult.Count => Items.Count;

    public static PagedResult<T> Empty(PageRequest page) => new(Array.Empty<T>(), page.Page, page.PageSize, 0);
}
