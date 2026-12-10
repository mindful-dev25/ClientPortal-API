using System.Net;
using ClientPortal.IntegrationTests.Infrastructure;
using ClientPortal_API.Utility.v1;
using NSubstitute;
using NSubstitute.ExceptionExtensions;

namespace ClientPortal.IntegrationTests.Security;

/// <summary>Plan S4: 5xx responses must not carry internal exception text.</summary>
public sealed class ErrorSanitizingTests : IClassFixture<ClientPortalApiFactory>
{
    private const int OwnClient = 7;

    private readonly ClientPortalApiFactory _factory;

    public ErrorSanitizingTests(ClientPortalApiFactory factory)
    {
        _factory = factory;
        _factory.ResetFakes();
    }

    [Fact]
    public async Task Server_error_body_keeps_the_error_code_but_hides_the_exception_message()
    {
        const string secret = "Login failed for user 'owd_sa' on server sql-prod-01";
        _factory.WidgetData.GetOrderStatusCountsAsync(OwnClient, Arg.Any<DateOnly>(), Arg.Any<CancellationToken>())
            .ThrowsAsync(new InvalidOperationException(secret));
        using var client = _factory.CreateClientFor(OwnClient);

        using var response = await client.GetAsync($"/api/v1/widgets/todays-orders/{OwnClient}");

        Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
        var raw = await response.Content.ReadAsStringAsync();
        Assert.DoesNotContain("sql-prod-01", raw);
        Assert.DoesNotContain("owd_sa", raw);

        var error = await response.ReadErrorAsync();
        Assert.Equal("WIDGET_GET", error.ErrorResponses[0].ErrorCode);
        Assert.Equal(ServerErrorSanitizingFilter.GenericMessage, error.ErrorResponses[1].ErrorMessage);
        Assert.StartsWith("Trace id:", error.ErrorResponses[1].ErrorDetails);
    }
}
