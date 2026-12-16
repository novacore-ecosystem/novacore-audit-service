using MongoDB.Bson;

using NovaCore.Audit.Domain.AuditLogs;
using NovaCore.BuildingBlock.Mongo;

namespace NovaCore.Audit.UnitTests.Domain;

public sealed class AuditLogStoredFieldsTests
{
    [Fact]
    public void AuditLog_KeepsItsStoredFieldNames()
    {
        MongoDocumentConventions.Register();
        var node = new AuditLogNode
        {
            EntityType = "User",
            EntityId = "1",
            Action = AuditAction.Updated,
            Changes = [new AuditLogChange
            {
                PropertyName = "Name",
                OldValue = "a",
                NewValue = "b",
            }],
        };
        var entry = new AuditLog
        {
            Id = Guid.NewGuid(),
            TenantId = Guid.NewGuid(),
            AppId = Guid.NewGuid(),
            Service = "account-service",
            Actor = "actor",
            CorrelationId = "correlation",
            Metadata = new AuditLogMetadata
            {
                ClientIp = "ip",
                UserAgent = "agent",
                BusinessAction = "action",
                Reason = "reason",
                RequestPath = "/x",
                TraceId = "trace",
            },
            RootEntityType = "User",
            RootEntityId = "1",
            Root = node,
            OccurredAt = DateTime.UtcNow,
        };

        var stored = entry.ToBsonDocument();

        Names(stored)
            .ShouldBe(
                [
                    "_id",
                    "created_at",
                    "updated_at",
                    "tenant_id",
                    "app_id",
                    "service",
                    "actor",
                    "correlation_id",
                    "metadata",
                    "root_entity_type",
                    "root_entity_id",
                    "root_action",
                    "root",
                    "occurred_at",
                ],
                ignoreOrder: true);
        Names(stored["metadata"].AsBsonDocument)
            .ShouldBe(
                [
                    "client_ip",
                    "user_agent",
                    "business_action",
                    "reason",
                    "request_path",
                    "trace_id",
                ],
                ignoreOrder: true);
        Names(stored["root"].AsBsonDocument)
            .ShouldBe(
                [
                    "node_id",
                    "parent_node_id",
                    "depth",
                    "entity_type",
                    "entity_id",
                    "action",
                    "changes",
                    "children",
                ],
                ignoreOrder: true);
        Names(stored["root"]["changes"][0].AsBsonDocument)
            .ShouldBe(
                ["property_name", "old_value", "new_value"],
                ignoreOrder: true);
        stored["root_action"].AsString.ShouldBe("Created");
        stored["root"]["action"].AsString.ShouldBe("Updated");
    }

    /// <summary>
    /// Lists the field names of a stored value
    /// </summary>
    /// <param name="document">Stored value</param>
    /// <returns>A collection of names</returns>
    private static IEnumerable<string> Names(BsonDocument document)
        => document.Names;
}
