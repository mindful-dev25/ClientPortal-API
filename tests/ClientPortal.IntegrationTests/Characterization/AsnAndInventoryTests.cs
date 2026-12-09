using System.Net;
using ClientPortal.IntegrationTests.Infrastructure;
using ClientPortal_API.DTOs.v1.Asn;
using ClientPortal_API.DTOs.v1.Inventory;
using NSubstitute;
using static ClientPortal.IntegrationTests.Infrastructure.HttpTestExtensions;

namespace ClientPortal.IntegrationTests.Characterization;

public sealed class AsnAndInventoryTests : IClassFixture<ClientPortalApiFactory>
{
    private const int OwnClient = 7;
    private const int OtherClient = 8;
    private const int AsnId = 501;
    private const int InventoryId = 301;

    private readonly ClientPortalApiFactory _factory;

    public AsnAndInventoryTests(ClientPortalApiFactory factory)
    {
        _factory = factory;
        _factory.ResetFakes();
    }

    // ---------- ASN ----------

    [Fact]
    public async Task Get_own_asn_returns_200()
    {
        _factory.Asns.GetAsnById(AsnId).Returns(new AsnDTO.GetAsn { ASNId = AsnId, ClientFKey = OwnClient });
        using var client = _factory.CreateClientFor(OwnClient);

        using var response = await client.GetAsync($"/api/v1/asn/{AsnId}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Get_asn_of_another_client_returns_401()
    {
        _factory.Asns.GetAsnById(AsnId).Returns(new AsnDTO.GetAsn { ASNId = AsnId, ClientFKey = OtherClient });
        using var client = _factory.CreateClientFor(OwnClient);

        using var response = await client.GetAsync($"/api/v1/asn/{AsnId}");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        var error = await response.ReadErrorAsync();
        Assert.Equal("ASN_GET", error.ErrorResponses[0].ErrorCode);
    }

    public static TheoryData<string, string> AsnWritesOnAnotherClientsAsn() => new()
    {
        { "PUT", $"/api/v1/asn/{AsnId}" },
        { "PATCH", $"/api/v1/asn/{AsnId}/deactivate" },
        { "POST", $"/api/v1/asn/{AsnId}/clone" },
        { "DELETE", $"/api/v1/asn/{AsnId}/item/9" },
    };

    [Theory]
    [MemberData(nameof(AsnWritesOnAnotherClientsAsn))]
    public async Task Asn_write_on_another_clients_asn_returns_401_and_changes_nothing(string method, string url)
    {
        _factory.Asns.GetAsnById(AsnId).Returns(new AsnDTO.GetAsn { ASNId = AsnId, ClientFKey = OtherClient });
        using var client = _factory.CreateClientFor(OwnClient);
        using var request = new HttpRequestMessage(new HttpMethod(method), url);
        if (method == "PUT")
        {
            request.Content = Json(ValidAsn());
        }

        using var response = await client.SendAsync(request);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.All(_factory.Asns.ReceivedCalls(), call => Assert.Equal(nameof(_factory.Asns.GetAsnById), call.GetMethodInfo().Name));
    }

    [Fact]
    public async Task Create_asn_uses_the_client_and_username_from_the_token()
    {
        _factory.Asns.UpsertAsnAsync(Arg.Any<int>(), Arg.Any<AsnDTO.UpdateAsn>(), Arg.Any<int?>())
            .Returns(new AsnDTO.GetAsn { ASNId = AsnId, ClientFKey = OwnClient });
        using var client = _factory.CreateClientFor(OwnClient, username: "alice");

        var body = ValidAsn();
        using var response = await client.PostAsync("/api/v1/asn", Json(body));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        await _factory.Asns.Received(1).UpsertAsnAsync(
            OwnClient,
            Arg.Is<AsnDTO.UpdateAsn>(a => a.CreatedBy == "alice" && a.ShipperName == "Acme Supplies" && a.CartonCount == 4),
            null);
    }

    [Fact]
    public async Task Create_asn_with_a_past_expected_date_returns_400()
    {
        using var client = _factory.CreateClientFor(OwnClient);

        using var response = await client.PostAsync("/api/v1/asn", Json(new
        {
            shipperName = "Acme Supplies",
            expectedDate = DateTime.UtcNow.AddDays(-3),
            carrier = "UPS",
            cartonCount = 4,
            palletCount = 1,
        }));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("ASN_CREATE", (await response.ReadErrorAsync()).ErrorResponses[0].ErrorCode);
        Assert.Empty(_factory.Asns.ReceivedCalls());
    }

    [Fact]
    public async Task Clone_own_asn_passes_the_username_and_blind_flag()
    {
        _factory.Asns.GetAsnById(AsnId).Returns(new AsnDTO.GetAsn { ASNId = AsnId, ClientFKey = OwnClient });
        _factory.Asns.CloneAsnAsync(OwnClient, "alice", AsnId, true).Returns(new AsnDTO.GetAsn { ASNId = AsnId + 1, ClientFKey = OwnClient });
        using var client = _factory.CreateClientFor(OwnClient, username: "alice");

        using var response = await client.PostAsync($"/api/v1/asn/{AsnId}/clone?isBlind=true", content: null);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        await _factory.Asns.Received(1).CloneAsnAsync(OwnClient, "alice", AsnId, true);
    }

    [Fact]
    public async Task Deactivate_own_asn_returns_202()
    {
        _factory.Asns.GetAsnById(AsnId).Returns(new AsnDTO.GetAsn { ASNId = AsnId, ClientFKey = OwnClient });
        using var client = _factory.CreateClientFor(OwnClient);

        using var response = await client.PatchAsync($"/api/v1/asn/{AsnId}/deactivate", content: null);

        Assert.Equal(HttpStatusCode.Accepted, response.StatusCode);
        await _factory.Asns.Received(1).DeactivateAsnAsync(OwnClient, AsnId);
    }

    // ---------- Inventory ----------

    [Fact]
    public async Task Get_own_inventory_returns_200()
    {
        _factory.Inventory.GetInventoryById(InventoryId).Returns(new InventoryDTO.GetInventory { InventoryID = InventoryId, ClientID = OwnClient });
        using var client = _factory.CreateClientFor(OwnClient);

        using var response = await client.GetAsync($"/api/v1/inventory/{InventoryId}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Get_inventory_of_another_client_returns_401()
    {
        _factory.Inventory.GetInventoryById(InventoryId).Returns(new InventoryDTO.GetInventory { InventoryID = InventoryId, ClientID = OtherClient });
        using var client = _factory.CreateClientFor(OwnClient);

        using var response = await client.GetAsync($"/api/v1/inventory/{InventoryId}");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Sku_update_sends_the_client_id_and_legacy_key_from_the_token_to_the_xml_api()
    {
        using var client = _factory.CreateClientFor(OwnClient);

        using var response = await client.PutAsync("/api/v1/inventory/SKU-1/sku-update", Json(new
        {
            skuData = new { sku = "SKU-1", title = "New title" },
            fieldsToUpdate = new[] { "title" },
        }));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        await _factory.XmlInventory.Received(1).UpdateInventorySKU(
            "SKU-1",
            Arg.Any<UpdateInventoryDTO.UpdateInventorySku>(),
            Arg.Is<List<string>>(fields => fields.SequenceEqual(new[] { "title" })),
            "7",
            TestTokens.WmsApiKey);
    }

    private static object ValidAsn() => new
    {
        clientRef = "REF-1",
        shipperName = "Acme Supplies",
        expectedDate = DateTime.UtcNow.AddDays(7),
        carrier = "UPS",
        cartonCount = 4,
        palletCount = 1,
        facilityCode = "DC1",
    };
}
