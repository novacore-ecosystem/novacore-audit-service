using NovaCore.Audit.Application.Features.Cleanups.Common;

namespace NovaCore.Audit.Persistence.Contexts.AuditLogs;

public static class AuditPurgeFilters
{
    /// <summary>
    /// Turns cleanup criteria into a query; it always keeps everything from the cutoff on
    /// </summary>
    /// <param name="criteria">Criteria</param>
    /// <returns>The query</returns>
    public static FilterDefinition<AuditLog> From(AuditPurgeCriteria criteria)
    {
        var builder = Builders<AuditLog>.Filter;
        var query = builder.Lt(x => x.OccurredAt, criteria.Before);

        if (criteria.Service is not null) query &= builder.Eq(
            x => x.Service,
            criteria.Service);
        if (criteria.TenantId is not null) query &= builder.Eq(
            x => x.TenantId,
            criteria.TenantId);
        if (criteria.RootEntityType is not null) query &= builder.Eq(
            x => x.RootEntityType,
            criteria.RootEntityType);

        return query;
    }
}
