namespace NovaCore.Audit.DbMigrator.Seeders.Permissions.Processors.PublishPermissionCatalog.Models;

public sealed record PermissionCatalog(
    IReadOnlyDictionary<string, PermissionEntry> Present,
    IReadOnlySet<string> Removed);
