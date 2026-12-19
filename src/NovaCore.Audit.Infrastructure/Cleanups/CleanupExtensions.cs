using MongoDB.Driver;

using NovaCore.BuildingBlock.BackgroundJobs;
using NovaCore.BuildingBlock.BackgroundJobs.Configuration;
using NovaCore.BuildingBlock.BackgroundJobs.Mongo;
using NovaCore.BuildingBlock.BackgroundJobs.Mongo.Configuration;

using NovaCore.Audit.Application.Features.Cleanups.Common;

namespace NovaCore.Audit.Infrastructure.Cleanups;

public static class CleanupExtensions
{
    /// <summary>
    /// Registers the cleanup settings and, unless turned off, the worker that runs the jobs
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <param name="configuration">Configuration</param>
    /// <param name="database">Database of the worker</param>
    /// <returns>The same collection</returns>
    internal static IServiceCollection AddCleanup(
        this IServiceCollection services,
        IConfiguration configuration,
        IMongoDatabase database)
    {
        var settings = configuration
            .GetSection(CleanupSettings.Section)
            .Get<CleanupSettings>() ?? new();
        services.AddSingleton(settings);
        if (!settings.Enabled) return services;

        if (!HasUsableLimits(settings))
            throw new InvalidOperationException(
                "Cleanup needs MinimumRetentionDays and BatchSize of at least 1 and MaxDeletesPerRun of at least BatchSize.");

        services.AddMongoJobStore(new MongoJobStoreOptions
        {
            Database = database,
            CollectionName = "audit_background_jobs",
        });
        services.AddBackgroundJobs(new BackgroundJobOptions
        {
            WorkerCount = 1,
            PollingInterval = TimeSpan.FromSeconds(10),
        });
        services.AddRecurringJob<CleanupRecurringJob>();

        return services;
    }

    /// <summary>
    /// Whether a run can make progress and always keeps something
    /// </summary>
    /// <param name="settings">Settings</param>
    /// <returns>True when usable</returns>
    private static bool HasUsableLimits(CleanupSettings settings)
        => settings.MinimumRetentionDays >= 1
            && settings.BatchSize >= 1
            && settings.MaxDeletesPerRun >= settings.BatchSize;
}
