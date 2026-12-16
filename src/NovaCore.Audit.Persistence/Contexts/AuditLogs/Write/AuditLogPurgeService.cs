using NovaCore.Audit.Application.Abstractions.Persistence.AuditLogs;
using NovaCore.Audit.Application.Features.Cleanups.Common;

namespace NovaCore.Audit.Persistence.Contexts.AuditLogs.Write;

public sealed class AuditLogPurgeService(
    AuditMongoContext context) : IAuditLogPurgeService
{
    public async Task<long> CountAsync(
        AuditPurgeCriteria criteria,
        CancellationToken ct = default)
    {
        var query = AuditPurgeFilters.From(criteria);

        return await context.AuditLogs.CountDocumentsAsync(
            query,
            cancellationToken: ct);
    }

    public async Task<DateTime?> FindOldestAsync(
        AuditPurgeCriteria criteria,
        CancellationToken ct = default)
    {
        var query = AuditPurgeFilters.From(criteria);

        return await context.AuditLogs
            .Find(query)
            .SortBy(x => x.OccurredAt)
            .Project(x => (DateTime?)x.OccurredAt)
            .FirstOrDefaultAsync(ct);
    }

    public async Task<int> DeleteBatchAsync(
        AuditPurgeCriteria criteria,
        int batchSize,
        CancellationToken ct = default)
    {
        var query = AuditPurgeFilters.From(criteria);
        var ids = await context.AuditLogs
            .Find(query)
            .SortBy(x => x.OccurredAt)
            .Limit(batchSize)
            .Project(x => x.Id)
            .ToListAsync(ct);
        if (ids.Count == 0) return 0;

        var chosen = Builders<AuditLog>.Filter.In(x => x.Id, ids);
        var result = await context.AuditLogs.DeleteManyAsync(chosen, ct);

        return (int)result.DeletedCount;
    }
}
