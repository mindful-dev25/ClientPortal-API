using ClientPortal.Application.Common.Caching;
using ClientPortal.Application.Facilities;
using ClientPortal.Application.ShipMethods;
using ClientPortal.Application.Widgets;
using ClientPortal.Infrastructure.Caching;
using ClientPortal.Infrastructure.LegacyXmlApi;
using ClientPortal.Infrastructure.Options;
using ClientPortal.Infrastructure.Persistence;
using ClientPortal.Infrastructure.Repositories;
using ClientPortal.Infrastructure.Sql;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http.Resilience;
using Microsoft.Extensions.Options;

namespace ClientPortal.Infrastructure;

public static class DependencyInjection
{
    /// <summary>
    /// Registers options (validated when the app starts), the stored-procedure executor, the cache and the
    /// XML API client. Configuration is read from the host's <see cref="IConfiguration"/> when first needed.
    /// </summary>
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddValidatedOptions<JwtOptions>(JwtOptions.SectionName);
        services.AddValidatedOptions<XmlApiOptions>(XmlApiOptions.SectionName);
        services.AddValidatedOptions<CacheOptions>(CacheOptions.SectionName);
        services.AddOptions<DatabaseOptions>()
            .Configure<IConfiguration>((options, configuration) =>
                options.ConnectionString = configuration.GetConnectionString(DatabaseOptions.ConnectionStringName) ?? string.Empty)
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddSingleton<ISqlConnectionFactory, SqlConnectionFactory>();
        services.AddScoped<IStoredProcedureExecutor, StoredProcedureExecutor>();

        // Repositories: one per feature, added as features migrate (Phase 4).
        services.AddScoped<IFacilityRepository, FacilityRepository>();
        services.AddScoped<IShipMethodRepository, ShipMethodRepository>();
        services.AddScoped<IWidgetRepository, WidgetRepository>();

        // Read-only EF context over the widget views.
        services.AddDbContext<WidgetViewsDbContext>((provider, options) => options
            .UseSqlServer(provider.GetRequiredService<IOptions<DatabaseOptions>>().Value.ConnectionString)
            .UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking));

        services.AddHybridCache();
        services.AddSingleton<ICacheService, HybridCacheService>();

        services.AddOwdXmlApiClient();
        services.AddXmlApiClient<XmlApiHealthCheck, XmlApiHealthCheck>(TimeSpan.FromSeconds(10));

        return services;
    }

    private static void AddOwdXmlApiClient(this IServiceCollection services)
    {
        services
            .AddHttpClient<IOwdXmlApiClient, OwdXmlApiClient>((provider, client) =>
                // The resilience pipeline below owns the timeouts.
                XmlApiHttpClient.Configure(client, provider.GetRequiredService<IOptions<XmlApiOptions>>().Value, Timeout.InfiniteTimeSpan))
            .ConfigurePrimaryHttpMessageHandler(provider =>
                XmlApiHttpClient.CreateHandler(provider.GetRequiredService<IOptions<XmlApiOptions>>().Value.PinnedCertificateSha256))
            .AddStandardResilienceHandler()
            .Configure((resilience, provider) =>
            {
                var timeout = TimeSpan.FromSeconds(provider.GetRequiredService<IOptions<XmlApiOptions>>().Value.TimeoutSeconds);

                // Every XML API call is a POST that may change data (hold, void, line items): never retry it.
                resilience.Retry.DisableForUnsafeHttpMethods();
                resilience.AttemptTimeout.Timeout = timeout;
                resilience.TotalRequestTimeout.Timeout = timeout + TimeSpan.FromSeconds(5);
                // The circuit breaker must sample at least twice the attempt timeout.
                resilience.CircuitBreaker.SamplingDuration = (timeout * 2) + TimeSpan.FromSeconds(1);
            });
    }

    private static void AddValidatedOptions<T>(this IServiceCollection services, string sectionName)
        where T : class
    {
        services.AddOptions<T>()
            .BindConfiguration(sectionName)
            .ValidateDataAnnotations()
            .ValidateOnStart();
    }
}
