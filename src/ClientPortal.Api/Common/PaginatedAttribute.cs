using System.Text.Json;
using ClientPortal.Application.Common.Paging;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace ClientPortal.Api.Common;

/// <summary>
/// For grid actions that return a <see cref="PagedResult{T}"/>: writes the paging numbers to the
/// <c>X-Pagination</c> header and returns only the items as the body. This is the v1 grid contract,
/// which the three grid controllers used to build by hand.
/// </summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public sealed class PaginatedAttribute : ResultFilterAttribute
{
    public const string HeaderName = "X-Pagination";

    /// <summary>
    /// Return 204 instead of 200 with <c>[]</c> when the page is empty. v1 is inconsistent here: the orders
    /// grid returns 204, the ASN and inventory grids return 200. Set it per action to keep each contract.
    /// </summary>
    public bool NoContentWhenEmpty { get; set; }

    public override void OnResultExecuting(ResultExecutingContext context)
    {
        if (context.Result is not ObjectResult { Value: IPagedResult page })
        {
            return;
        }

        // Same PascalCase names as the legacy header.
        var header = new { page.CurrentPage, page.PageSize, page.TotalRows, page.TotalPages, page.IsLastPage };
        context.HttpContext.Response.Headers[HeaderName] = JsonSerializer.Serialize(header);

        context.Result = page.Count == 0 && NoContentWhenEmpty
            ? new NoContentResult()
            : new OkObjectResult(page.Items);
    }
}
