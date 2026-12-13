using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

using NovaCore.BuildingBlock.Persistence.Mongo.DependencyInjection;

namespace NovaCore.Audit.Persistence;

public static class DependencyInjection
{
    private const string _defaultDatabase = "nova_core";

    /// <summary>
    /// Registers the Mongo storage of the service.
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <param name="configuration">Configuration</param>
    /// <returns>The same collection</returns>
    public static IServiceCollection AddPersistence(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration["Mongo:ConnectionString"]
            ?? throw new InvalidOperationException("Mongo:ConnectionString is not configured.");
        var database = configuration["Mongo:Database"] ?? _defaultDatabase;

        services.AddPersistenceMongoContext<AuditMongoContext>(connectionString, database);

        return services;
    }
}
