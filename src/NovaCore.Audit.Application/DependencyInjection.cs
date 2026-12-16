using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

using NovaCore.BuildingBlock.Application;

namespace NovaCore.Audit.Application;

public static class DependencyInjection
{
    /// <summary>
    /// Registers the use cases
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <returns>The same collection</returns>
    public static IServiceCollection AddApplication(
        this IServiceCollection services)
    {
        var assembly = typeof(DependencyInjection).Assembly;
        services.AddMediatR(config => config.RegisterServicesFromAssembly(assembly));
        services.AddValidatorsFromAssembly(assembly);
        services.AddApplicationBehaviors();
        services.TryAddSingleton(TimeProvider.System);

        return services;
    }
}
