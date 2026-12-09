using Microsoft.Extensions.DependencyInjection;

namespace ClientPortal.Application;

public static class DependencyInjection
{
    /// <summary>
    /// Registers the application services (use cases). Empty until features move here in Phase 4;
    /// Program.cs already calls it so each migrated feature only adds a line here.
    /// </summary>
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        return services;
    }
}
