using ClientPortal.Application.Common.Caching;
using ClientPortal.Application.Facilities;
using ClientPortal.Application.ShipMethods;
using ClientPortal.Application.Widgets;
using ClientPortal_API.Data.v1;
using ClientPortal_API.DTOs.v1;
using ClientPortal_API.Schemas.v1;
using ClientPortal_API.Services.v1;
using ClientPortal_API.Services.v1.Asn;
using ClientPortal_API.Services.v1.Inventory;
using ClientPortal_API.Services.v1.Inventory.XMLService;
using ClientPortal_API.Services.v1.Orders;
using ClientPortal_API.Services.v1.Orders.XMLService;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using NSubstitute;
using NSubstitute.ClearExtensions;

namespace ClientPortal.IntegrationTests.Infrastructure;

/// <summary>
/// Hosts the real API pipeline (routing, auth, filters, controllers, serialization) in memory.
/// Every service that would reach SQL Server or the OWD XML API is replaced by an NSubstitute fake,
/// and the EF context (users and refresh tokens) uses the in-memory provider.
/// </summary>
public sealed class ClientPortalApiFactory : WebApplicationFactory<Program>
{
    public const string JwtKey = "integration-tests-only-signing-key-0123456789-abcdefghijklmnop";
    public const string XmlApiAuthKey = "integration-tests-xml-api-key";

    private readonly string _databaseName = $"client-portal-tests-{Guid.NewGuid():N}";

    public IOrderService Orders { get; } = Substitute.For<IOrderService>();
    public IXmlOrderService XmlOrders { get; } = Substitute.For<IXmlOrderService>();
    public IAsnService Asns { get; } = Substitute.For<IAsnService>();
    public IInventoryService Inventory { get; } = Substitute.For<IInventoryService>();
    public IXmlInventoryService XmlInventory { get; } = Substitute.For<IXmlInventoryService>();
    // Migrated features (Phase 4) are faked at the repository, so the real service, controller and
    // exception handler run.
    public IShipMethodRepository ShipMethods { get; } = Substitute.For<IShipMethodRepository>();
    public IFacilityRepository Facilities { get; } = Substitute.For<IFacilityRepository>();
    public IWidgetRepository WidgetData { get; } = Substitute.For<IWidgetRepository>();

    public IGridService<GridResult<GridDTO.GetOrder>, GridDTO.GetOrderGridSearchParameters> OrderGrid { get; } =
        Substitute.For<IGridService<GridResult<GridDTO.GetOrder>, GridDTO.GetOrderGridSearchParameters>>();

    public IGridService<GridResult<GridDTO.GetInventory>, GridDTO.GetInventoryGridSearchParameters> InventoryGrid { get; } =
        Substitute.For<IGridService<GridResult<GridDTO.GetInventory>, GridDTO.GetInventoryGridSearchParameters>>();

    public IGridService<GridResult<GridDTO.GetAsn>, GridDTO.GetAsnGridSearchParameters> AsnGrid { get; } =
        Substitute.For<IGridService<GridResult<GridDTO.GetAsn>, GridDTO.GetAsnGridSearchParameters>>();

    private IEnumerable<object> AllFakes => new object[]
    {
        Orders, XmlOrders, Asns, Inventory, XmlInventory, ShipMethods, Facilities, WidgetData,
        OrderGrid, InventoryGrid, AsnGrid,
    };

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        builder.ConfigureAppConfiguration((_, config) => config.AddInMemoryCollection(new Dictionary<string, string?>
        {
            // Never opened: every SQL-backed service is faked below.
            ["ConnectionStrings:OWDDB"] = "Server=tests.invalid;Database=unused;Integrated Security=true",
            ["JWT:Key"] = JwtKey,
            ["JWT:Issuer"] = "client-portal-tests",
            ["JWT:Audience"] = "client-portal-tests",
            ["XMLAPI:HOST_URL"] = "https://xml-api.tests.invalid/",
            ["XMLAPI:AuthKey"] = XmlApiAuthKey,
            // Tests log in many times from one address. RateLimitingTests lowers this to exercise the limit.
            ["RateLimiting:Auth:PermitLimit"] = "100000",
        }));

        builder.ConfigureTestServices(services =>
        {
            services.RemoveAll<DbContextOptions<DataContext>>();
            services.AddDbContext<DataContext>(options => options.UseInMemoryDatabase(_databaseName));

            Replace(services, Orders);
            Replace(services, XmlOrders);
            Replace(services, Asns);
            Replace(services, Inventory);
            Replace(services, XmlInventory);
            Replace(services, ShipMethods);
            Replace(services, Facilities);
            Replace(services, WidgetData);

            // No caching between requests: each test sets its own fake data. Caching is unit-tested.
            Replace<ICacheService>(services, new PassThroughCacheService());
            Replace(services, OrderGrid);
            Replace(services, InventoryGrid);
            Replace(services, AsnGrid);
        });
    }

    /// <summary>Clears configured return values and recorded calls on every fake.</summary>
    public void ResetFakes()
    {
        foreach (var fake in AllFakes)
        {
            fake.ClearSubstitute(ClearOptions.All);
        }
    }

    /// <summary>Clears the in-memory user and refresh-token tables, then adds the given users.</summary>
    public void SeedUsers(params Auth.OwdUsers[] users)
    {
        using var scope = Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<DataContext>();

        db.userRefreshToken.RemoveRange(db.userRefreshToken);
        db.owdUsers.RemoveRange(db.owdUsers);
        db.SaveChanges();

        // Re-seeded users reuse ids, so stop tracking the deleted instances before adding.
        db.ChangeTracker.Clear();
        db.owdUsers.AddRange(users);
        db.SaveChanges();
    }

    /// <summary>Runs a query against the in-memory EF context.</summary>
    public T QueryDb<T>(Func<DataContext, T> query)
    {
        using var scope = Services.CreateScope();
        return query(scope.ServiceProvider.GetRequiredService<DataContext>());
    }

    private static void Replace<TService>(IServiceCollection services, TService instance)
        where TService : class
    {
        services.RemoveAll<TService>();
        services.AddSingleton(instance);
    }
}
