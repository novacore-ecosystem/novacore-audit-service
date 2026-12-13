using NovaCore.Audit.Domain.Cleanups;

namespace NovaCore.Audit.Application.Abstractions.Persistence.Cleanups;

public interface ICleanupRunWriteService
{
    /// <summary>
    /// Stores a run that has started.
    /// </summary>
    /// <param name="run">Cleanup run</param>
    Task AddAsync(
        AuditCleanupRun run,
        CancellationToken ct = default);

    /// <summary>
    /// Saves how a run ended.
    /// </summary>
    /// <param name="run">Cleanup run</param>
    Task FinishAsync(
        AuditCleanupRun run,
        CancellationToken ct = default);

    /// <summary>
    /// Marks every run still shown as running as failed.
    /// </summary>
    /// <param name="now">Current time in UTC</param>
    Task FailInterruptedAsync(
        DateTime now,
        CancellationToken ct = default);
}
