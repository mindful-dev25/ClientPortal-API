using System.Text.Json;
using ClientPortal.Application.Facilities;
using ClientPortal.Application.ShipMethods;
using ClientPortal.Infrastructure.Repositories;
using ClientPortal.Infrastructure.Sql;
using NSubstitute;

namespace ClientPortal.UnitTests.Features;

/// <summary>Facilities and ship methods: the first features migrated in Phase 4.</summary>
public sealed class ReferenceDataTests
{
    private readonly IStoredProcedureExecutor _procedures = Substitute.For<IStoredProcedureExecutor>();

    [Fact]
    public async Task Facilities_come_from_their_procedure_without_parameters()
    {
        var rows = new List<FacilityDto> { new("DC1", "Dallas") };
        _procedures.QueryJsonAsync<List<FacilityDto>>(Arg.Any<StoredProcedureCall>(), Arg.Any<JsonSerializerOptions?>(), Arg.Any<CancellationToken>())
            .Returns(rows);
        using var cts = new CancellationTokenSource();

        var result = await new FacilityService(new FacilityRepository(_procedures)).GetFacilitiesAsync(cts.Token);

        Assert.Equal(rows, result);
        await _procedures.Received(1).QueryJsonAsync<List<FacilityDto>>(
            Arg.Is<StoredProcedureCall>(c => c.Name == "dbo.p_portal_get_facilities_json" && c.Parameters == null && !c.UsesErrorOutputs),
            Arg.Any<JsonSerializerOptions?>(),
            cts.Token);
    }

    [Fact]
    public async Task Ship_methods_come_from_their_procedure_without_parameters()
    {
        var rows = new List<ShipMethodDto> { new("UPS Ground", "UPS.GND") };
        _procedures.QueryJsonAsync<List<ShipMethodDto>>(Arg.Any<StoredProcedureCall>(), Arg.Any<JsonSerializerOptions?>(), Arg.Any<CancellationToken>())
            .Returns(rows);

        var result = await new ShipMethodService(new ShipMethodRepository(_procedures)).GetShippingMethodsAsync(CancellationToken.None);

        Assert.Equal(rows, result);
        await _procedures.Received(1).QueryJsonAsync<List<ShipMethodDto>>(
            Arg.Is<StoredProcedureCall>(c => c.Name == "dbo.p_portal_get_ship_methods_json" && c.Parameters == null && !c.UsesErrorOutputs),
            Arg.Any<JsonSerializerOptions?>(),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task No_rows_give_an_empty_list()
    {
        _procedures.QueryJsonAsync<List<FacilityDto>>(Arg.Any<StoredProcedureCall>(), Arg.Any<JsonSerializerOptions?>(), Arg.Any<CancellationToken>())
            .Returns((List<FacilityDto>?)null);
        _procedures.QueryJsonAsync<List<ShipMethodDto>>(Arg.Any<StoredProcedureCall>(), Arg.Any<JsonSerializerOptions?>(), Arg.Any<CancellationToken>())
            .Returns((List<ShipMethodDto>?)null);

        Assert.Empty(await new FacilityRepository(_procedures).GetAllAsync(CancellationToken.None));
        Assert.Empty(await new ShipMethodRepository(_procedures).GetAllAsync(CancellationToken.None));
    }

    [Fact]
    public void Procedure_json_and_response_json_use_the_v1_PascalCase_names()
    {
        // Same deserialization as the executor's default (case-sensitive), same names out as v1.
        var facilities = JsonSerializer.Deserialize<List<FacilityDto>>("""[{"Code":"DC1","Display":"Dallas"}]""")!;
        var shipMethods = JsonSerializer.Deserialize<List<ShipMethodDto>>("""[{"ListValue":"UPS Ground","ReferenceNum":"UPS.GND"}]""")!;

        Assert.Equal(new FacilityDto("DC1", "Dallas"), Assert.Single(facilities));
        Assert.Equal(new ShipMethodDto("UPS Ground", "UPS.GND"), Assert.Single(shipMethods));

        var web = new JsonSerializerOptions(JsonSerializerDefaults.Web); // what MVC uses
        Assert.Equal("""{"Code":"DC1","Display":"Dallas"}""", JsonSerializer.Serialize(facilities[0], web));
        Assert.Equal("""{"ListValue":"UPS Ground","ReferenceNum":"UPS.GND"}""", JsonSerializer.Serialize(shipMethods[0], web));
    }
}
