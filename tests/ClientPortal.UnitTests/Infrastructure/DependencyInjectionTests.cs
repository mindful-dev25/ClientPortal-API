using ClientPortal.Application.Common.Caching;
using ClientPortal.Application.Widgets;
using ClientPortal.Infrastructure;
using ClientPortal.Infrastructure.LegacyXmlApi;
using ClientPortal.Infrastructure.Options;
using ClientPortal.Infrastructure.Sql;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace ClientPortal.UnitTests.Infrastructure;

/// <summary>AddInfrastructure registers everything it promises, and bad configuration stops the app at start.</summary>
public sealed class DependencyInjectionTests
{
    private static Dictionary<string, string?> ValidConfiguration() => new()
    {
        ["ConnectionStrings:OWDDB"] = "Server=tests.invalid;Database=unused;Integrated Security=true",
        ["JWT:Key"] = new string('k', 32),
        ["XMLAPI:HOST_URL"] = "https://xml.tests.invalid/",
        ["XMLAPI:AuthKey"] = "auth",
        ["MemCache:AbsoluteTTL"] = "120",
    };

    [Fact]
    public void Services_resolve_with_valid_configuration()
    {
        using var provider = Build(ValidConfiguration());
        using var scope = provider.CreateScope();

        provider.GetRequiredService<IStartupValidator>().Validate();

        Assert.NotNull(scope.ServiceProvider.GetRequiredService<IStoredProcedureExecutor>());
        Assert.NotNull(scope.ServiceProvider.GetRequiredService<ICacheService>());
        Assert.NotNull(scope.ServiceProvider.GetRequiredService<ISqlConnectionFactory>());
        Assert.NotNull(scope.ServiceProvider.GetRequiredService<XmlApiHealthCheck>());
        Assert.NotNull(scope.ServiceProvider.GetRequiredService<IWidgetRepository>()); // builds the EF view context, opens nothing

        // Resolving the client builds its resilience pipeline, which validates the timeout settings.
        Assert.NotNull(scope.ServiceProvider.GetRequiredService<IOwdXmlApiClient>());
    }

    [Fact]
    public void Options_are_bound_from_the_existing_configuration_keys()
    {
        using var provider = Build(ValidConfiguration());

        Assert.Equal("https://xml.tests.invalid/", provider.GetRequiredService<IOptions<XmlApiOptions>>().Value.HostUrl);
        Assert.Equal("2.9", provider.GetRequiredService<IOptions<XmlApiOptions>>().Value.ApiVersion);
        Assert.Equal(120, provider.GetRequiredService<IOptions<CacheOptions>>().Value.AbsoluteTTL);
        Assert.StartsWith("Server=tests.invalid", provider.GetRequiredService<IOptions<DatabaseOptions>>().Value.ConnectionString);
        Assert.Equal("tests.invalid", provider.GetRequiredService<ISqlConnectionFactory>().Create().DataSource);
    }

    [Theory]
    [InlineData("JWT:Key", "short", "JWT:Key must be at least 32 bytes")]
    [InlineData("JWT:Key", null, "Key")]
    [InlineData("XMLAPI:HOST_URL", null, "HostUrl")]
    [InlineData("XMLAPI:HOST_URL", "not a url", "HostUrl")]
    [InlineData("XMLAPI:AuthKey", null, "AuthKey")]
    [InlineData("ConnectionStrings:OWDDB", null, "ConnectionStrings:OWDDB is missing")]
    [InlineData("MemCache:AbsoluteTTL", "0", "AbsoluteTTL")]
    public void Invalid_configuration_fails_at_startup(string key, string? value, string expectedMessage)
    {
        var configuration = ValidConfiguration();
        configuration[key] = value;
        using var provider = Build(configuration);

        var ex = Assert.ThrowsAny<Exception>(() => provider.GetRequiredService<IStartupValidator>().Validate());

        Assert.Contains(expectedMessage, ex.ToString());
    }

    private static ServiceProvider Build(Dictionary<string, string?> values)
    {
        var services = new ServiceCollection();
        services.AddSingleton<IConfiguration>(new ConfigurationBuilder().AddInMemoryCollection(values).Build());
        services.AddLogging();
        services.AddInfrastructure();
        return services.BuildServiceProvider(new ServiceProviderOptions { ValidateScopes = true });
    }
}
