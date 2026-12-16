using NovaCore.Audit.Application.Abstractions.Persistence.Cleanups;

namespace NovaCore.Audit.Persistence.Contexts.Cleanups.Read;

public sealed class CleanupRunReadService(
    AuditMongoContext context) : ICleanupRunReadService
{
    public async Task<PaginatedResult<AuditCleanupRun>> SearchAsync(
        Guid? jobId,
        int page,
        int pageSize,
        CancellationToken ct = default)
    {
        var builder = Builders<AuditCleanupRun>.Filter;
        var query = jobId is null
            ? builder.Empty
            : builder.Eq(x => x.JobId, jobId.Value);

        var items = await context.CleanupRuns
            .Find(query)
            .SortByDescending(x => x.CreatedAt)
            .Page(page, pageSize)
            .ToListAsync(ct);
        var total = await context.CleanupRuns.CountForPagingAsync(query, ct);

        return PaginatedResult<AuditCleanupRun>.Create(
            items,
            page,
            pageSize,
            total);
    }
}
