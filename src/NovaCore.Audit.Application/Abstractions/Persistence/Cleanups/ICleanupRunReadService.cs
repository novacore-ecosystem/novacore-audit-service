using NovaCore.Audit.Domain.Cleanups;

namespace NovaCore.Audit.Application.Abstractions.Persistence.Cleanups;

public interface ICleanupRunReadService
{
    /// <summary>
    /// Lists runs, newest first.
    /// </summary>
    /// <param name="jobId">Only runs of this job; empty for all</param>
    /// <param name="page">Page number from 1</param>
    /// <param name="pageSize">Runs per page</param>
    /// <returns>One page of runs</returns>
    Task<PaginatedResult<AuditCleanupRun>> SearchAsync(
        Guid? jobId,
        int page,
        int pageSize,
        CancellationToken ct = default);
}
