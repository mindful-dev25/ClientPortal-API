using System.Text.Json;
using ClientPortal.Api.Common;
using ClientPortal.Application.Common.Exceptions;
using Microsoft.AspNetCore.Http;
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

    private static async Task<(int Status, JsonElement Error)> Handle(Exception exception, string environment = "Production", string? errorCode = null)
    {
        var hostEnvironment = Substitute.For<IHostEnvironment>();
        hostEnvironment.EnvironmentName.Returns(environment);

        var context = new DefaultHttpContext
        {
            RequestServices = new ServiceCollection().BuildServiceProvider(),
            TraceIdentifier = "trace-1",
        };
        context.Response.Body = new MemoryStream();

        if (errorCode is not null)
        {
            context.SetEndpoint(new Endpoint(_ => Task.CompletedTask, new EndpointMetadataCollection(new ErrorCodeAttribute(errorCode)), "test"));
        }

        var handled = await new ApiExceptionHandler(NullLogger<ApiExceptionHandler>.Instance, hostEnvironment)
            .TryHandleAsync(context, exception, CancellationToken.None);

        Assert.True(handled);
        context.Response.Body.Position = 0;
        using var body = await JsonDocument.ParseAsync(context.Response.Body);
        var error = Assert.Single(body.RootElement.GetProperty("errorResponses").EnumerateArray());
        return (context.Response.StatusCode, error.Clone());
    }
}
