using System.Text.Json;
using ClientPortal.Api.Common;
using ClientPortal.Application.Common.Paging;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Routing;

namespace ClientPortal.UnitTests.Api;

public sealed class PaginatedAttributeTests
{
    [Fact]
    public void Paging_goes_to_the_header_and_items_to_the_body()
    {
        var context = Execute(new PaginatedAttribute(), new PagedResult<string>(new[] { "a", "b" }, 2, 2, 5));

        var body = Assert.IsType<OkObjectResult>(context.Result);
        Assert.Equal(new[] { "a", "b" }, body.Value);

        using var header = JsonDocument.Parse(context.HttpContext.Response.Headers[PaginatedAttribute.HeaderName].ToString());
        Assert.Equal(2, header.RootElement.GetProperty("CurrentPage").GetInt32());
        Assert.Equal(2, header.RootElement.GetProperty("PageSize").GetInt32());
        Assert.Equal(5, header.RootElement.GetProperty("TotalRows").GetInt32());
        Assert.Equal(3, header.RootElement.GetProperty("TotalPages").GetInt32());
        Assert.False(header.RootElement.GetProperty("IsLastPage").GetBoolean());
    }

    [Theory]
    [InlineData(false, typeof(OkObjectResult))] // ASN and inventory grids
    [InlineData(true, typeof(NoContentResult))] // orders grid
    public void Empty_pages_follow_the_actions_contract(bool noContentWhenEmpty, Type expected)
    {
        var context = Execute(new PaginatedAttribute { NoContentWhenEmpty = noContentWhenEmpty }, PagedResult<string>.Empty(new PageRequest(1, 10)));

        Assert.IsType(expected, context.Result);
        Assert.True(context.HttpContext.Response.Headers.ContainsKey(PaginatedAttribute.HeaderName));
    }

    [Fact]
    public void Other_results_are_left_alone()
    {
        var notFound = new NotFoundResult();

        var context = Execute(new PaginatedAttribute(), notFound);

        Assert.Same(notFound, context.Result);
        Assert.False(context.HttpContext.Response.Headers.ContainsKey(PaginatedAttribute.HeaderName));
    }

    private static ResultExecutingContext Execute(PaginatedAttribute filter, object result)
    {
        var actionResult = result as IActionResult ?? new ObjectResult(result);
        var context = new ResultExecutingContext(
            new ActionContext(new DefaultHttpContext(), new RouteData(), new ActionDescriptor()),
            new List<IFilterMetadata>(),
            actionResult,
            controller: new object());

        filter.OnResultExecuting(context);
        return context;
    }
}
