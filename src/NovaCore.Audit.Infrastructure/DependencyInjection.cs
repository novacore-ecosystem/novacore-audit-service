using MongoDB.Driver;

using NovaCore.BuildingBlock.Infrastructure.Extensions;

using NovaCore.Audit.Infrastructure.Actors;
using NovaCore.Audit.Infrastructure.Cleanups;
using NovaCore.Audit.Infrastructure.Messaging;

namespace NovaCore.Audit.Infrastructure;

public static class DependencyInjection
{
    private const string _defaultDatabase = "nova_core";

    /// <summary>
    /// Registers event consumption, the actor lookup and the cleanup worker
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <param name="configuration">Configuration</param>
    /// <returns>The same collection</returns>
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var database = GetDatabase(configuration);
        services
            .AddAppLogger()
            .AddActorDirectory(configuration)
            .AddCleanup(configuration, database)
            .AddMessaging(configuration, database);

        return services;
    }

    /// <summary>
    /// Opens the Mongo database of the inbox and the background jobs
    /// </summary>
    /// <param name="configuration">Configuration</param>
    /// <returns>The database</returns>
    internal static IMongoDatabase GetDatabase(IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("MongoDB")
            ?? throw new InvalidOperationException("ConnectionStrings:MongoDB is not configured.");

        return new MongoClient(connectionString).GetDatabase(
            configuration["Mongo:Database"] ?? _defaultDatabase);
    }
}
