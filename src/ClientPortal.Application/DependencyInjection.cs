using ClientPortal.Application.Dashboard;
using ClientPortal.Application.Facilities;
using ClientPortal.Application.ShipMethods;
using ClientPortal.Application.Widgets;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace ClientPortal.Application;

public static class DependencyInjection
{
    /// <summary>
    /// Registers the application services (use cases). Each feature migrated in Phase 4 adds its line here
    /// and removes its lines from the API's AddLegacyFeatures.
    /// </summary>
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IFacilityService, FacilityService>();
        services.AddScoped<IShipMethodService, ShipMethodService>();
        services.AddScoped<IWidgetService, WidgetService>();
        services.AddScoped<IDashboardService, DashboardService>();

        // "Today" for the widgets; tests replace it.
        services.TryAddSingleton(TimeProvider.System);

        return services;
    }
}
