using Microsoft.Extensions.Logging;

using NovaCore.BuildingBlock.Contract.Accounts.Events;
using NovaCore.BuildingBlock.Messaging.Outbox.Publishing;
using NovaCore.BuildingBlock.Migration.Processors;
using NovaCore.Audit.Application.Common.Permissions;
using NovaCore.Audit.DbMigrator.Seeders.Permissions.Processors.PublishPermissionCatalog.History;

namespace NovaCore.Audit.DbMigrator.Seeders.Permissions.Processors.PublishPermissionCatalog;

/// <summary>
/// Folds the permission history of this service and publishes the result as a catalog change.
/// </summary>
/// <remarks>
/// Every present permission is sent each run; the receiver only adds what it lacks.
/// </remarks>
public sealed class PublishPermissionCatalogProcessor(
    IEventOutbox outbox,
    ILogger<PublishPermissionCatalogProcessor> logger) : ProcessorBase<ProcessorOptions>
{
    private const string _historyFolder = "PermissionHistory";
    private const string _serviceName = "audit-service";

    public override string Name => PermissionSeederKeys.PublishPermissionCatalog;

    protected override async Task ProcessAsync(CancellationToken ct)
    {
        var files = PermissionHistoryLoader.Load(Path.Combine(AppContext.BaseDirectory, _historyFolder));
        var catalog = PermissionCatalogFolder.Fold(files);
        PermissionCatalogVerifier.Verify(catalog, GetDeclaredKeys());

        var upserts = catalog.Present.Values
            .Select(x => new PermissionChange(
                x.Key,
                x.Group,
                x.Providers,
                CatalogOperation.Upsert,
                []));
        var removals = catalog.Removed
            .Select(x => new PermissionChange(
                x,
                null,
                [],
                CatalogOperation.Remove,
                []));
        var changes = upserts.Concat(removals);
        var integrationEvent = new PermissionCatalogChangedIntegrationEvent(
            _serviceName,
            [],
            [.. changes]);
        await outbox.EnqueueAsync(integrationEvent, ct);

        logger.LogInformation(
            "Permission catalog queued: {Present} present, {Removed} removed",
            catalog.Present.Count,
            catalog.Removed.Count);
    }

    /// <summary>
    /// Lists the permission keys declared in code.
    /// </summary>
    /// <returns>A collection of keys</returns>
    private static IEnumerable<string> GetDeclaredKeys()
    {
        var keys = typeof(AuditPermissions)
            .GetNestedTypes()
            .SelectMany(x => x.GetFields())
            .Where(x => x.IsLiteral)
            .Select(x => (string)x.GetRawConstantValue()!);

        return keys;
    }
}
