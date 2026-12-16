using MongoDB.Bson;
using MongoDB.Driver;

using NovaCore.Audit.Application.Features.Cleanups.Common;
using NovaCore.Audit.Domain.AuditLogs;
using NovaCore.Audit.Persistence.Contexts.AuditLogs;

namespace NovaCore.Audit.UnitTests.Persistence;

public sealed class AuditPurgeFilterTests
{
    [Fact]
    public void Filter_AlwaysStopsAtTheCutoff()
    {
        var query = Render(
            new AuditPurgeCriteria(
                DateTime.UtcNow,
                null,
                null,
                null));

        query.Names.ShouldBe(["occurred_at"]);
        query["occurred_at"].AsBsonDocument.Names.ShouldBe(["$lt"]);
    }

    [Fact]
    public void Filter_NarrowsByEverySetValue()
    {
        var query = Render(
            new AuditPurgeCriteria(
                DateTime.UtcNow,
                "account-service",
                Guid.NewGuid(),
                "User"));

        query.Names.ShouldBe(
            [
                "occurred_at",
                "service",
                "tenant_id",
                "root_entity_type",
            ],
            ignoreOrder: true);
    }

    /// <summary>
    /// Renders the query as the database receives it
    /// </summary>
    /// <param name="criteria">Criteria</param>
    /// <returns>The query</returns>
    private static BsonDocument Render(AuditPurgeCriteria criteria)
    {
        var context = StorageFixture.Context();
        var args = new RenderArgs<AuditLog>(
            context.AuditLogs.DocumentSerializer,
            context.AuditLogs.Settings.SerializerRegistry);

        return AuditPurgeFilters.From(criteria).Render(args);
    }
}
