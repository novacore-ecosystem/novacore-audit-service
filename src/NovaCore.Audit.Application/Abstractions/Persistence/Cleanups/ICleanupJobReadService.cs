using NovaCore.Audit.Domain.Cleanups;

namespace NovaCore.Audit.Application.Abstractions.Persistence.Cleanups;

public interface ICleanupJobReadService
{
    /// <summary>
    /// Lists every job by name
    /// </summary>
    /// <returns>A collection of jobs</returns>
    Task<IReadOnlyList<AuditCleanupJob>> ListAsync(
        CancellationToken ct = default);

    /// <summary>
    /// Finds one job
    /// </summary>
    /// <param name="id">Job id</param>
    /// <returns>The job, or null</returns>
    Task<AuditCleanupJob?> FindAsync(
        Guid id,
        CancellationToken ct = default);
}
