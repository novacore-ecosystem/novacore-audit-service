using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

using NovaCore.BuildingBlock.Persistence.Mongo.DependencyInjection;

using NovaCore.Audit.Application.Abstractions.Persistence.AuditLogs;
using NovaCore.Audit.Application.Abstractions.Persistence.Cleanups;
using NovaCore.Audit.Persistence.Contexts.AuditLogs.Read;
using NovaCore.Audit.Persistence.Contexts.AuditLogs.Write;
using NovaCore.Audit.Persistence.Contexts.Cleanups.Read;
using NovaCore.Audit.Persistence.Contexts.Cleanups.Write;

namespace NovaCore.Audit.Persistence;

public static class DependencyInjection
{
    private const string _defaultDatabase = "nova_core";

    /// <summary>
    /// Registers the Mongo storage of the service
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <param name="configuration">Configuration</param>
    /// <returns>The same collection</returns>
    public static IServiceCollection AddPersistence(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("MongoDB")
            ?? throw new InvalidOperationException("ConnectionStrings:MongoDB is not configured.");
        var database = configuration["Mongo:Database"] ?? _defaultDatabase;

        services.AddPersistenceMongoContext<AuditMongoContext>(
            connectionString,
            database);
        services.TryAddSingleton(TimeProvider.System);

        services.AddScoped<IAuditLogReadService, AuditLogReadService>();
        services.AddScoped<IAuditLogWriteService, AuditLogWriteService>();
        services.AddScoped<IAuditLogPurgeService, AuditLogPurgeService>();
        services.AddScoped<ICleanupJobReadService, CleanupJobReadService>();
        services.AddScoped<ICleanupJobWriteService, CleanupJobWriteService>();
        services.AddScoped<ICleanupRunReadService, CleanupRunReadService>();
        services.AddScoped<ICleanupRunWriteService, CleanupRunWriteService>();

        return services;
    }
}
