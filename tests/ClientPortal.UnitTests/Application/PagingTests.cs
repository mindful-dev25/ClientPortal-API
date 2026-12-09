using ClientPortal.Application.Common.Exceptions;
using ClientPortal.Application.Common.Paging;

namespace ClientPortal.UnitTests.Application;

public sealed class PagingTests
{
    private static readonly SortWhitelist Sort = new("order_date", "status");

    [Fact]
    public void A_valid_request_is_returned_unchanged()
    {
        var page = new PageRequest(2, 50, "status", "DESC");

        Assert.Same(page, page.EnsureValid(Sort));
    }

    [Fact]
    public void Absent_sort_values_are_allowed()
    {
        new PageRequest(1, 1).EnsureValid(Sort);
        new PageRequest(1, PageRequest.MaxPageSize, string.Empty, string.Empty).EnsureValid(Sort);
    }

    [Fact]
    public void Every_problem_is_reported_at_once()
    {
        var ex = Assert.Throws<RequestValidationException>(() =>
            new PageRequest(0, 101, "order_date; drop table x", "sideways").EnsureValid(Sort));

        Assert.Equal(new[] { "page", "pageSize", "sortBy", "sortDirection" }, ex.Errors.Keys.Order());
    }

    [Theory]
    [InlineData("Status")] // exact match only
    [InlineData("status ")]
    [InlineData("other")]
    public void Sort_fields_must_be_whitelisted_exactly(string sortBy)
    {
        var ex = Assert.Throws<RequestValidationException>(() => new PageRequest(1, 10, sortBy).EnsureValid(Sort));

        Assert.Equal("sortBy", Assert.Single(ex.Errors).Key);
    }

    [Theory]
    [InlineData(0, 10, 0, true)]
    [InlineData(1, 10, 10, true)]
    [InlineData(1, 10, 11, false)]
    [InlineData(2, 10, 11, true)]
    [InlineData(3, 25, 100, false)]
    public void Paged_results_compute_total_pages_and_last_page(int current, int size, int total, bool isLast)
    {
        var result = new PagedResult<int>(new[] { 1 }, current, size, total);

        Assert.Equal((int)Math.Ceiling(total / (double)size), result.TotalPages);
        Assert.Equal(isLast, result.IsLastPage);
    }

    [Fact]
    public void Empty_page_keeps_the_requested_page_numbers()
    {
        var result = PagedResult<string>.Empty(new PageRequest(3, 20));

        Assert.Empty(result.Items);
        Assert.Equal(3, result.CurrentPage);
        Assert.Equal(20, result.PageSize);
        Assert.Equal(0, result.TotalRows);
    }
}
