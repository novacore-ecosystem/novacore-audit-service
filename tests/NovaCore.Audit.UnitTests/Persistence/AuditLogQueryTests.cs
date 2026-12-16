using MongoDB.Bson;
using MongoDB.Driver;

using NovaCore.Audit.Application.Features.AuditLogs.DTOs;
using NovaCore.Audit.Domain.AuditLogs;
using NovaCore.Audit.Persistence.Contexts.AuditLogs;
using NovaCore.Audit.Persistence.Contexts.AuditLogs.Read;
using NovaCore.Audit.Persistence.Engine;

namespace NovaCore.Audit.UnitTests.Persistence;

public sealed class AuditLogQueryTests
{
    private readonly AuditMongoContext _context = StorageFixture.Context();

    [Fact]
    public void Filter_UsesEverySetValue()
    {
        var filter = new AuditLogFilter
        {
            TenantId = Guid.NewGuid(),
            AppId = Guid.NewGuid(),
            Service = "account-service",
            RootEntityType = "User",
            RootEntityId = "1",
            Action = AuditAction.Deleted,
            Actor = "a",
            CorrelationId = "c",
            From = DateTime.UtcNow.AddDays(-1),
            To = DateTime.UtcNow,
        };

        var query = Render(AuditLogFilters.From(filter));

        foreach (var field in new[] { "tenant_id", "app_id", "service", "root_entity_type", "root_entity_id", "root_action", "actor", "correlation_id", "occurred_at" })
            query.ShouldContain(field);
        query.ShouldContain("Deleted");
    }

    [Fact]
    public void Filter_IsEmptyWithoutValues()
    {
        Render(AuditLogFilters.From(new AuditLogFilter())).ShouldBe("{ }");
    }

    [Fact]
    public void List_LeavesTheChangeTreeInTheDatabase()
    {
        var query = new AuditLogReadService(_context).ListQuery(
            FilterDefinition<AuditLog>.Empty)
            .ToString()!;

        query.ShouldContain("metadata.business_action");
        query.ShouldNotContain("\"root\" :");
        query.ShouldNotContain("root.changes");
    }

    [Fact]
    public void Statistics_CanBeTranslatedToAggregations()
    {
        var service = new AuditLogReadService(_context);
        var all = FilterDefinition<AuditLog>.Empty;

        service
            .ByActionQuery(all)
            .ToString()!
            .ShouldContain("$root_action");
        service
            .ByServiceQuery(all)
            .ToString()!
            .ShouldContain("$service");
        service
            .ByRecordTypeQuery(all)
            .ToString()!
            .ShouldContain("$limit");
        service
            .ByDayQuery(all)
            .ToString()!
            .ShouldContain("$occurred_at");
    }

    /// <summary>
    /// Renders a filter as the database receives it
    /// </summary>
    /// <param name="filter">Filter</param>
    /// <returns>The query text</returns>
    private string Render(FilterDefinition<AuditLog> filter)
    {
        var args = new RenderArgs<AuditLog>(
            _context.AuditLogs.DocumentSerializer,
            _context.AuditLogs.Settings.SerializerRegistry);

        return filter.Render(args).ToJson();
    }
}
