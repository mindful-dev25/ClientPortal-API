using System.Diagnostics;
using ClientPortal.Api.Common;
using ClientPortal.Infrastructure.LegacyXmlApi;
using ClientPortal_API.Schemas.v1;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.OpenApi.Models;

namespace ClientPortal.Api.Extensions;

public static class ApiPipelineExtensions
{
    public static WebApplication UseApi(this WebApplication app)
    {
        app.UseForwardedHeaders();

        // Every environment: ApiExceptionHandler writes the error body (with exception details in Development,
        // replacing the developer exception page). The delegate is only a fallback if no handler took it.
        app.UseExceptionHandler(new ExceptionHandlerOptions { ExceptionHandler = WriteFallbackErrorAsync });

        app.UseRateLimiter();
        app.UseAuthentication();
        app.UseSwaggerWithPublicPathBase();
        app.UseAuthorization();

        app.MapHealthChecks("/health", new HealthCheckOptions { Predicate = _ => false }).AllowAnonymous();
        app.MapHealthChecks("/health/ready", new HealthCheckOptions { Predicate = check => check.Tags.Contains(HealthTags.Ready) }).AllowAnonymous();
        app.MapControllers();

        return app;
    }

    /// <summary>
    /// Swagger. <c>PublicPathBase</c> is the prefix the reverse proxy puts in front of the API's own routes
    /// (nginx serves /api/... and strips it, so public URLs look like /api/api/v1/...). Only Swagger needs it,
    /// to build public URLs, so "Try it out" works through the proxy. UsePathBase is not used: every route
    /// already starts with /api, so it would strip that from every request.
    /// </summary>
    private static void UseSwaggerWithPublicPathBase(this WebApplication app)
    {
        var publicPathBase = app.Configuration["PublicPathBase"]?.TrimEnd('/') ?? string.Empty;

        app.UseSwagger(options =>
        {
            if (publicPathBase.Length > 0)
            {
                options.PreSerializeFilters.Add((document, request) =>
                    document.Servers = new List<OpenApiServer>
                    {
                        new() { Url = $"{request.Scheme}://{request.Host.Value}{publicPathBase}" },
                    });
            }
        });

        app.UseSwaggerUI(options => options.SwaggerEndpoint($"{publicPathBase}/swagger/v1/swagger.json", "ClientPortal API"));
    }

    private static Task WriteFallbackErrorAsync(HttpContext context)
    {
        context.Response.StatusCode = StatusCodes.Status500InternalServerError;
        return context.Response.WriteAsJsonAsync(new API.ErrorResponses
        {
            errorResponses = new[]
            {
                new API.ErrorResponse
                {
                    errorCode = "UNHANDLED_ERROR",
                    errorMessage = ApiExceptionHandler.GenericMessage,
                    errorDetails = $"Trace id: {Activity.Current?.Id ?? context.TraceIdentifier}",
                },
            },
        });
    }
}
