using ClientPortal.Infrastructure.LegacyXmlApi;
using ClientPortal_API.Data.v1;
using ClientPortal_API.DTOs.v1;
using ClientPortal_API.Schemas.v1;
using ClientPortal_API.Services.v1;
using ClientPortal_API.Services.v1.Asn;
using ClientPortal_API.Services.v1.Facility;
using ClientPortal_API.Services.v1.Inventory;
using ClientPortal_API.Services.v1.Inventory.XMLService;
using ClientPortal_API.Services.v1.Orders;
using ClientPortal_API.Services.v1.Orders.XMLService;
using ClientPortal_API.Services.v1.ShipMethodList;
using ClientPortal_API.Utility.v1;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ClientPortal.Api.Extensions;

/// <summary>
/// The v1 services that still live in this project (namespace ClientPortal_API). Each feature moves to
/// Application/Infrastructure in Phase 4 and its lines leave this method; when it is empty, it goes.
/// </summary>
public static class LegacyFeatureExtensions
{
    public static IServiceCollection AddLegacyFeatures(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<DataContext>(options => options.UseSqlServer(configuration.GetConnectionString("OWDDB")));
        services.AddHealthChecks().AddDbContextCheck<DataContext>("sql", tags: new[] { HealthTags.Ready });

        // The v1 actions validate their own input and build their own 400 bodies.
        services.Configure<ApiBehaviorOptions>(options => options.SuppressModelStateInvalidFilter = true);

        services.AddScoped<IWidgetService, WidgetService>();
        services.AddScoped<IGridService<GridResult<GridDTO.GetOrder>, GridDTO.GetOrderGridSearchParameters>, OrderGridService>();
        services.AddScoped<IGridService<GridResult<GridDTO.GetInventory>, GridDTO.GetInventoryGridSearchParameters>, InventoryGridService>();
        services.AddScoped<IGridService<GridResult<GridDTO.GetAsn>, GridDTO.GetAsnGridSearchParameters>, AsnGridService>();
        services.AddScoped<IDashboardService, DashboardService>();
        services.AddScoped<JWTService>();
        services.AddScoped<UserService>();
        services.AddScoped<IOrderService, OrderService>();
        services.AddScoped<IAsnService, AsnService>();
        services.AddScoped<IInventoryService, InventoryService>();
        services.AddScoped<IShipMethodListService, ShipMethodListService>();
        services.AddScoped<IFacilityService, FacilityService>();

        services.AddXmlApiClient<IXmlOrderService, XmlOrderService>(TimeSpan.FromSeconds(60));
        services.AddXmlApiClient<IXmlInventoryService, XmlInventoryService>(TimeSpan.FromSeconds(30));

        // The legacy services cache in IMemoryCache with hand-kept keys; new code uses ICacheService.
        services.AddMemoryCache();
        services.AddSingleton<ICacheInvalidator, CacheInvalidator>();

        return services;
    }
}
