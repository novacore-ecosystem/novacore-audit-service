using Microsoft.Extensions.Logging;

using NovaCore.BuildingBlock.Messaging.Outbox.Publishing;
using NovaCore.BuildingBlock.Migration.Execution;
using NovaCore.BuildingBlock.Migration.Seeders;
using NovaCore.Audit.DbMigrator.Seeders.Permissions.Processors.PublishPermissionCatalog;

namespace NovaCore.Audit.DbMigrator.Seeders.Permissions;

/// <summary>
/// Publishes the permissions of this service to the service that owns the catalog
/// </summary>
public sealed class PermissionSeeder(
    IEventOutbox outbox,
    ILoggerFactory loggerFactory) : SeederBase<SeederOptions>
{
    public override string Name => PermissionSeederKeys.Name;

    protected override async Task SeedAsync(
        SeedExecution execution,
        CancellationToken ct)
    {
        await RunProcessorAsync(
            new PublishPermissionCatalogProcessor(
                outbox,
                loggerFactory.CreateLogger<PublishPermissionCatalogProcessor>()),
            ct);
    }
}
