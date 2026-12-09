using System.Diagnostics;
using ClientPortal.Application.Common.Exceptions;
using ClientPortal_API.Schemas.v1;
using Microsoft.AspNetCore.Diagnostics;

namespace ClientPortal.Api.Common;

/// <summary>
/// Turns exceptions into the v1 error body (<c>{ "errorResponses": [ ... ] }</c>), so actions need no
/// try/catch. Replaces the ~158 hand-written ErrorResponse blocks as features migrate (Phase 4).
/// <list type="bullet">
/// <item><see cref="AppException"/> subclasses map to fixed statuses and their message is returned.</item>
/// <item>Anything else is a 500 with a generic message and the trace id; the exception is logged.
/// In Development the details include the exception, which replaces the developer exception page.</item>
/// </list>
/// The body stays in the v1 shape. Switching to RFC 9457 ProblemDetails is a contract change for the
/// frontend (plan §6, question 4) and belongs to Phase 6.
/// </summary>
public sealed class ApiExceptionHandler(ILogger<ApiExceptionHandler> log, IHostEnvironment environment) : IExceptionHandler
{
    public const string GenericMessage = "An unexpected error occurred.";

    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        var (status, defaultCode) = Classify(exception);
        var traceId = Activity.Current?.Id ?? httpContext.TraceIdentifier;

        if (status >= StatusCodes.Status500InternalServerError)
        {
            log.LogError(exception, "Request failed with {StatusCode}, trace id {TraceId}", status, traceId);
        }
        else
        {
            log.LogInformation("Request rejected with {StatusCode} ({ExceptionType}): {Message}", status, exception.GetType().Name, exception.Message);
        }

        // The middleware clears the endpoint before calling handlers; the feature keeps it.
        var endpoint = httpContext.Features.Get<IExceptionHandlerFeature>()?.Endpoint ?? httpContext.GetEndpoint();
        var errorCode = endpoint?.Metadata.GetMetadata<ErrorCodeAttribute>()?.Code ?? defaultCode;

        var error = new API.ErrorResponse
        {
            errorCode = errorCode,
            errorMessage = status >= StatusCodes.Status500InternalServerError ? GenericMessage : exception.Message,
            errorDetails = Details(exception, status, traceId),
            errorInfoUrl = null,
        };

        httpContext.Response.StatusCode = status;
        await httpContext.Response.WriteAsJsonAsync(new API.ErrorResponses { errorResponses = new[] { error } }, cancellationToken);
        return true;
    }

    /// <summary>HTTP status and default error code for an exception.</summary>
    public static (int Status, string Code) Classify(Exception exception) => exception switch
    {
        NotFoundException => (StatusCodes.Status404NotFound, "NOT_FOUND"),
        RequestValidationException => (StatusCodes.Status400BadRequest, "VALIDATION_FAILED"),
        ForbiddenException => (StatusCodes.Status403Forbidden, "FORBIDDEN"),
        ConflictException => (StatusCodes.Status409Conflict, "CONFLICT"),
        ExternalServiceException => (StatusCodes.Status502BadGateway, "UPSTREAM_ERROR"),
        UnauthorizedAccessException => (StatusCodes.Status401Unauthorized, "UNAUTHORIZED"),
        BadHttpRequestException badRequest => (badRequest.StatusCode, "BAD_REQUEST"),
        _ => (StatusCodes.Status500InternalServerError, "UNHANDLED_ERROR"),
    };

    private string? Details(Exception exception, int status, string traceId)
    {
        if (exception is RequestValidationException { Errors.Count: > 0 } validation)
        {
            return string.Join("; ", validation.Errors.Select(e => $"{e.Key}: {string.Join(" ", e.Value)}"));
        }

        if (status >= StatusCodes.Status500InternalServerError && environment.IsDevelopment())
        {
            return $"Trace id: {traceId}. {exception}";
        }

        return $"Trace id: {traceId}";
    }
}
