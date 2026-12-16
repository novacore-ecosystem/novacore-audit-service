using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Driver;

using NovaCore.Audit.Domain.AuditLogs;
using NovaCore.Audit.Persistence.Engine;

namespace NovaCore.Audit.UnitTests.Persistence;

public sealed class AuditContextTests
{
    [Fact]
    public void Collections_KeepTheirNames()
    {
        var context = StorageFixture.Context();

        context.AuditLogs.CollectionNamespace.CollectionName.ShouldBe("audit_logs");
        context.CleanupJobs.CollectionNamespace.CollectionName.ShouldBe("audit_cleanup_jobs");
        context.CleanupRuns.CollectionNamespace.CollectionName.ShouldBe("audit_cleanup_runs");
    }

    [Fact]
    public void AStoredEntryCanBeReadBack()
    {
        StorageFixture.Context();
        var entry = SampleEntries.Create("a");

        var read = BsonSerializer.Deserialize<AuditLog>(entry.ToBsonDocument());

        read.Id.ShouldBe(entry.Id);
        read.Root.Changes.Single().NewValue.ShouldBe("b");
    }

    [Fact]
    public void Indexes_CoverTheHistoryOfOneRecord()
    {
        var context = StorageFixture.Context();
        var render = new RenderArgs<AuditLog>(
            context.AuditLogs.DocumentSerializer,
            context.AuditLogs.Settings.SerializerRegistry);

        var indexes = AuditIndexes.AuditLogs()
            .Select(x => x.Keys.Render(render).ToJson())
            .ToArray();

        indexes.ShouldContain(x => x.StartsWith("{ \"root_entity_type\""));
    }
}
