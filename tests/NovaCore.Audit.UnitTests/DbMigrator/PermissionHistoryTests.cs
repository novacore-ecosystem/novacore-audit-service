using NovaCore.BuildingBlock.Migration;
using NovaCore.Audit.Application.Common.Permissions;
using NovaCore.Audit.DbMigrator.Seeders.Permissions.Processors.PublishPermissionCatalog.History;
using NovaCore.Audit.DbMigrator.Seeders.Permissions.Processors.PublishPermissionCatalog.Models;

namespace NovaCore.Audit.UnitTests.DbMigrator;

public sealed class PermissionHistoryTests
{
    [Fact]
    public void History_MatchesTheDeclaredPermissions()
    {
        var directory = PermissionHistoryLoader.SeedsFolder;
        var declared = typeof(AuditPermissions)
            .GetNestedTypes()
            .SelectMany(x => x.GetFields())
            .Select(x => (string)x.GetRawConstantValue()!);

        var files = PermissionHistoryLoader.Load(directory);
        var catalog = PermissionCatalogFolder.Fold(files);

        Should.NotThrow(() => PermissionCatalogVerifier.Verify(
            catalog,
            declared));
    }
}
