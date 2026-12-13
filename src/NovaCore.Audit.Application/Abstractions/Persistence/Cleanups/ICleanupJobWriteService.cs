using NovaCore.Audit.Domain.Cleanups;

namespace NovaCore.Audit.Application.Abstractions.Persistence.Cleanups;

public interface ICleanupJobWriteService
{
    /// <summary>
    /// Stores a new job.
    /// </summary>
    /// <param name="job">Cleanup job</param>
    Task AddAsync(
        AuditCleanupJob job,
        CancellationToken ct = default);

    /// <summary>
    /// Saves the changed rule and schedule of a job.
    /// </summary>
    /// <param name="job">Cleanup job</param>
    Task UpdateRuleAsync(
        AuditCleanupJob job,
        CancellationToken ct = default);

    /// <summary>
    /// Turns the schedule of a job on or off.
    /// </summary>
    /// <param name="id">Job id</param>
    /// <param name="enabled">Is enabled</param>
    /// <param name="nextRunAt">Next scheduled run</param>
    /// <param name="updatedBy">Operator</param>
    Task SetEnabledAsync(
        Guid id,
        bool enabled,
        DateTime? nextRunAt,
        string? updatedBy,
        CancellationToken ct = default);

    /// <summary>
    /// Asks for one run as soon as possible.
    /// </summary>
    /// <param name="id">Job id</param>
    /// <param name="requestedBy">Operator</param>
    Task RequestRunAsync(
        Guid id,
        string requestedBy,
        CancellationToken ct = default);

    /// <summary>
    /// Records a finished run and schedules the next one.
    /// </summary>
    /// <param name="id">Job id</param>
    /// <param name="ranAt">Time of the run</param>
    /// <param name="nextRunAt">Next scheduled run</param>
    Task CompleteRunAsync(
        Guid id,
        DateTime ranAt,
        DateTime? nextRunAt,
        CancellationToken ct = default);

    /// <summary>
    /// Removes a job; its runs are kept.
    /// </summary>
    /// <param name="id">Job id</param>
    Task DeleteAsync(
        Guid id,
        CancellationToken ct = default);
}
