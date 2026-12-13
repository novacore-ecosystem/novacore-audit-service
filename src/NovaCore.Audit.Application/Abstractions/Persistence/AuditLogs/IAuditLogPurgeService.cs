using NovaCore.Audit.Application.Features.Cleanups.Common;

namespace NovaCore.Audit.Application.Abstractions.Persistence.AuditLogs;

/// <summary>
/// The only way entries leave the log.
/// </summary>
public interface IAuditLogPurgeService
{
    /// <summary>
    /// Counts the entries a cleanup would delete.
    /// </summary>
    /// <param name="criteria">Criteria</param>
    /// <returns>Number of entries</returns>
    Task<long> CountAsync(
        AuditPurgeCriteria criteria,
        CancellationToken ct = default);

    /// <summary>
    /// Finds the time of the oldest entry a cleanup would delete.
    /// </summary>
    /// <param name="criteria">Criteria</param>
    /// <returns>The time, or null when nothing matches</returns>
    Task<DateTime?> FindOldestAsync(
        AuditPurgeCriteria criteria,
        CancellationToken ct = default);

    /// <summary>
    /// Deletes the oldest matching entries.
    /// </summary>
    /// <param name="criteria">Criteria</param>
    /// <param name="batchSize">Most entries to delete</param>
    /// <returns>Number of deleted entries</returns>
    Task<int> DeleteBatchAsync(
        AuditPurgeCriteria criteria,
        int batchSize,
        CancellationToken ct = default);
}
