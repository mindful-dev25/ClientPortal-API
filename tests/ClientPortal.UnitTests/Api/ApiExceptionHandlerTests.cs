using System.Text.Json;
using ClientPortal.Api.Common;
using ClientPortal.Application.Common.Exceptions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;

namespace ClientPortal.UnitTests.Api;

public sealed class ApiExceptionHandlerTests
{
    public static TheoryData<Exception, int, string> Mappings => new()
    {
        { new NotFoundException("Order", 5), 404, "NOT_FOUND" },
        { new RequestValidationException("sku", "required"), 400, "VALIDATION_FAILED" },
        { new ForbiddenException(), 403, "FORBIDDEN" },
        { new ConflictException("duplicate"), 409, "CONFLICT" },
        { new ExternalServiceException("The OWD XML API"), 502, "UPSTREAM_ERROR" },
        { new UnauthorizedAccessException("no client"), 401, "UNAUTHORIZED" },
        { new ClientAccessDeniedException(8), 401, "UNAUTHORIZED" },
        { new BadHttpRequestException("too large", 413), 413, "BAD_REQUEST" },
        { new InvalidOperationException("boom"), 500, "UNHANDLED_ERROR" },
    };

    [Theory]
    [MemberData(nameof(Mappings))]
    public void Exceptions_map_to_fixed_statuses(Exception exception, int status, string code)
    {
        Assert.Equal((status, code), ApiExceptionHandler.Classify(exception));
    }

    [Fact]
    public async Task Expected_errors_return_their_message_in_the_v1_body()
    {
        var (status, error) = await Handle(new NotFoundException("Order", 5));

        Assert.Equal(404, status);
        Assert.Equal("NOT_FOUND", error.GetProperty("errorCode").GetString());
        Assert.Equal("Order 5 was not found.", error.GetProperty("errorMessage").GetString());
        Assert.StartsWith("Trace id: ", error.GetProperty("errorDetails").GetString());
    }

    [Fact]
    public async Task Validation_errors_list_each_field()
    {
        var errors = new Dictionary<string, string[]> { ["page"] = new[] { "Page must be 1 or more." } };

        var (status, error) = await Handle(new RequestValidationException(errors));

        Assert.Equal(400, status);
        Assert.Equal("page: Page must be 1 or more.", error.GetProperty("errorDetails").GetString());
    }

    [Theory]
    [InlineData("Production")]
    [InlineData("Development")]
    public async Task Unexpected_errors_hide_their_message(string environment)
    {
        var (status, error) = await Handle(new InvalidOperationException("Login failed for user 'sa' on sql-prod-01"), environment);

        Assert.Equal(500, status);
        Assert.Equal("UNHANDLED_ERROR", error.GetProperty("errorCode").GetString());
        Assert.Equal(ApiExceptionHandler.GenericMessage, error.GetProperty("errorMessage").GetString());

        var details = error.GetProperty("errorDetails").GetString()!;
        Assert.StartsWith("Trace id: ", details);
        // Only Development shows the exception, replacing the developer exception page.
        Assert.Equal(environment == "Development", details.Contains("sql-prod-01", StringComparison.Ordinal));
    }

    [Fact]
    public async Task Endpoint_error_code_overrides_the_default()
    {
        var (_, error) = await Handle(new NotFoundException("ASN", 9), errorCode: "ASN_GET");

        Assert.Equal("ASN_GET", error.GetProperty("errorCode").GetString());
    }

    [Fact]
    public async Task Endpoint_summary_gives_the_two_item_v1_body()
    {
        var contract = new ErrorCodeAttribute("GET_FACILITIES") { Message = "Error getting facilities.", Details = "An error occurred while getting facilities" };

        var (status, errors) = await HandleAll(new InvalidOperationException("Login failed for user 'sa'"), contract: contract);

        Assert.Equal(500, status);
        Assert.Equal(2, errors.Length);
        Assert.All(errors, e => Assert.Equal("GET_FACILITIES", e.GetProperty("errorCode").GetString()));
        Assert.Equal("Error getting facilities.", errors[0].GetProperty("errorMessage").GetString());
        Assert.Equal("An error occurred while getting facilities", errors[0].GetProperty("errorDetails").GetString());
        Assert.Equal(ApiExceptionHandler.GenericMessage, errors[1].GetProperty("errorMessage").GetString());
        Assert.DoesNotContain(errors, e => e.ToString().Contains("sa'", StringComparison.Ordinal));
    }

    [Fact]
    public void Details_placeholders_take_the_route_values()
    {
        var routeValues = new RouteValueDictionary { ["client_id"] = "7" };

        Assert.Equal("Widget for Client Id: 7", ApiExceptionHandler.ExpandRouteValues("Widget for Client Id: {client_id}", routeValues));
        Assert.Equal("Unknown {other} stays", ApiExceptionHandler.ExpandRouteValues("Unknown {other} stays", routeValues));
        Assert.Null(ApiExceptionHandler.ExpandRouteValues(null, routeValues));
    }

    [Fact]
    public async Task Requests_cancelled_by_the_client_get_499_and_no_body()
    {
        var (status, errors) = await HandleAll(new OperationCanceledException(), requestAborted: true);

        Assert.Equal(ApiExceptionHandler.ClientClosedRequest, status);
        Assert.Empty(errors);
    }

    [Fact]
    public async Task Cancellation_without_an_aborted_request_is_a_server_error()
    {
        // For example a timeout inside the server: it must not be hidden as a client disconnect.
        var (status, _) = await Handle(new TaskCanceledException());

        Assert.Equal(500, status);
    }

    private static async Task<(int Status, JsonElement Error)> Handle(Exception exception, string environment = "Production", string? errorCode = null)
    {
        var (status, errors) = await HandleAll(exception, environment, errorCode is null ? null : new ErrorCodeAttribute(errorCode));
        return (status, Assert.Single(errors));
    }

    private static async Task<(int Status, JsonElement[] Errors)> HandleAll(
        Exception exception, string environment = "Production", ErrorCodeAttribute? contract = null, bool requestAborted = false)
    {
        var hostEnvironment = Substitute.For<IHostEnvironment>();
        hostEnvironment.EnvironmentName.Returns(environment);

        var context = new DefaultHttpContext
        {
            RequestServices = new ServiceCollection().BuildServiceProvider(),
            TraceIdentifier = "trace-1",
        };
        context.Response.Body = new MemoryStream();

        if (contract is not null)
        {
            context.SetEndpoint(new Endpoint(_ => Task.CompletedTask, new EndpointMetadataCollection(contract), "test"));
        }

        if (requestAborted)
        {
            var aborted = new CancellationTokenSource();
            aborted.Cancel();
            context.RequestAborted = aborted.Token;
        }

        var handled = await new ApiExceptionHandler(NullLogger<ApiExceptionHandler>.Instance, hostEnvironment)
            .TryHandleAsync(context, exception, CancellationToken.None);

        Assert.True(handled);
        context.Response.Body.Position = 0;
        if (context.Response.Body.Length == 0)
        {
            return (context.Response.StatusCode, Array.Empty<JsonElement>());
        }

        using var body = await JsonDocument.ParseAsync(context.Response.Body);
        var errors = body.RootElement.GetProperty("errorResponses").EnumerateArray().Select(e => e.Clone()).ToArray();
        return (context.Response.StatusCode, errors);
    }
}
