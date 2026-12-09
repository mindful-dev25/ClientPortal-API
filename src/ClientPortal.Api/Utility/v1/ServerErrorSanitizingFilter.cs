using System.Diagnostics;
using ClientPortal.Api.Common;
using ClientPortal_API.Schemas.v1;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace ClientPortal_API.Utility.v1;

/// <summary>
/// Stops 5xx responses from carrying internal exception text (SQL errors, host names, stack details) to callers
/// (plan item S4). Controllers put the exception message in the second and later <c>errorResponses</c> items.
/// For status 500 and above those items are replaced by a generic message and a trace id that can be found in
/// the logs. The first item, written by hand in each action, is kept, so the response shape does not change.
/// Temporary: goes in Phase 4, when actions stop building error blocks and throw for ApiExceptionHandler instead.
/// </summary>
public sealed class ServerErrorSanitizingFilter : IAlwaysRunResultFilter
{
    public const string GenericMessage = ApiExceptionHandler.GenericMessage;

    public void OnResultExecuting(ResultExecutingContext context)
    {
        if (context.Result is not ObjectResult { StatusCode: >= 500, Value: API.ErrorResponses body } ||
            body.errorResponses is null)
        {
            return;
        }

        var traceId = Activity.Current?.Id ?? context.HttpContext.TraceIdentifier;

        for (var i = 1; i < body.errorResponses.Length; i++)
        {
            var item = body.errorResponses[i];
            item.errorMessage = GenericMessage;
            item.errorDetails = $"Trace id: {traceId}";
        }
    }

    public void OnResultExecuted(ResultExecutedContext context)
    {
    }
}
