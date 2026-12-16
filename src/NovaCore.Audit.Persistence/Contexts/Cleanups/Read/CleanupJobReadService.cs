using NovaCore.Audit.Application.Abstractions.Persistence.Cleanups;

namespace NovaCore.Audit.Persistence.Contexts.Cleanups.Read;

public sealed class CleanupJobReadService(
    AuditMongoContext context) : ICleanupJobReadService
{
    public async Task<IReadOnlyList<AuditCleanupJob>> ListAsync(
        CancellationToken ct = default)
    {
        return await context.CleanupJobs
            .Find(FilterDefinition<AuditCleanupJob>.Empty)
            .SortBy(x => x.Name)
            .ToListAsync(ct);
    }

    public async Task<AuditCleanupJob?> FindAsync(
        Guid id,
        CancellationToken ct = default)
    {
        return await context.CleanupJobs
            .Find(x => x.Id == id)
            .FirstOrDefaultAsync(ct);
    }
}
