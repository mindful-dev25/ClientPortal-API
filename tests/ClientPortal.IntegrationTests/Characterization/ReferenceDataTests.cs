using System.Net;
using ClientPortal.Application.Facilities;
using ClientPortal.Application.ShipMethods;
using ClientPortal.IntegrationTests.Infrastructure;
using ClientPortal_API.Utility.v1;
using NSubstitute;
using NSubstitute.ExceptionExtensions;

namespace ClientPortal.IntegrationTests.Characterization;

/// <summary>
/// Facilities and ship methods, the first features migrated to the new layers (Phase 4). Pins the v1
/// body and error contract: PascalCase item names, and the two-item error body with the action's code.
/// </summary>
public sealed class ReferenceDataTests : IClassFixture<ClientPortalApiFactory>
{
    private readonly ClientPortalApiFactory _factory;

    public ReferenceDataTests(ClientPortalApiFactory factory)
    {
        _factory = factory;
        _factory.ResetFakes();
    }

    [Fact]
    public async Task Facilities_are_returned_with_v1_names()
    {
        _factory.Facilities.GetAllAsync(Arg.Any<CancellationToken>()).Returns(new[] { new FacilityDto("DC1", "Dallas") });
        using var client = _factory.CreateClientFor(7);

        using var response = await client.GetAsync("/api/v1/facilities");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("""[{"Code":"DC1","Display":"Dallas"}]""", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task Ship_methods_are_returned_with_v1_names()
    {
        _factory.ShipMethods.GetAllAsync(Arg.Any<CancellationToken>()).Returns(new[] { new ShipMethodDto("UPS Ground", "UPS.GND") });
        using var client = _factory.CreateClientFor(7);

        using var response = await client.GetAsync("/api/v1/shipmethodlists/getshippingmethods");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("""[{"ListValue":"UPS Ground","ReferenceNum":"UPS.GND"}]""", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task Empty_lists_are_200_with_an_empty_array()
    {
        _factory.Facilities.GetAllAsync(Arg.Any<CancellationToken>()).Returns(Array.Empty<FacilityDto>());
        using var client = _factory.CreateClientFor(7);

        using var response = await client.GetAsync("/api/v1/facilities");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("[]", await response.Content.ReadAsStringAsync());
    }

    [Theory]
    [InlineData("/api/v1/facilities", "GET_FACILITIES", "Error getting facilities.")]
    [InlineData("/api/v1/shipmethodlists/getshippingmethods", "SHIP_METHODS_GET", "Error retrieving the Shipping Methods.")]
    public async Task Database_failure_gives_the_v1_error_body_without_internal_details(string url, string errorCode, string summary)
    {
        const string secret = "Login failed for user 'portal' on sql-prod-01";
        _factory.Facilities.GetAllAsync(Arg.Any<CancellationToken>()).ThrowsAsync(new InvalidOperationException(secret));
        _factory.ShipMethods.GetAllAsync(Arg.Any<CancellationToken>()).ThrowsAsync(new InvalidOperationException(secret));
        using var client = _factory.CreateClientFor(7);

        using var response = await client.GetAsync(url);

        Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
        var body = await response.Content.ReadAsStringAsync();
        Assert.DoesNotContain("sql-prod-01", body);

        var error = await response.ReadErrorAsync();
        Assert.Equal(2, error.ErrorResponses.Length);
        Assert.All(error.ErrorResponses, e => Assert.Equal(errorCode, e.ErrorCode));
        Assert.Equal(summary, error.ErrorResponses[0].ErrorMessage);
        Assert.Equal(ServerErrorSanitizingFilter.GenericMessage, error.ErrorResponses[1].ErrorMessage);
        Assert.StartsWith("Trace id:", error.ErrorResponses[1].ErrorDetails);
    }
}
