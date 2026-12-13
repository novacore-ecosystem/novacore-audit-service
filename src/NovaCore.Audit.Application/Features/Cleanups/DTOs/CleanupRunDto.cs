using NovaCore.Audit.Domain.Cleanups;
using NovaCore.Audit.Domain.Cleanups.Enums;

namespace NovaCore.Audit.Application.Features.Cleanups.DTOs;

public sealed record CleanupRunDto(
    Guid Id,
    Guid JobId,
    string JobName,
    CleanupTrigger Trigger,
    string? RequestedBy,
    DateTime Cutoff,
    long DeletedCount,
    CleanupRunStatus Status,
    string? Error,
    DateTime StartedAt,
    DateTime? FinishedAt)
{
    /// <summary>
    /// Copies a stored run.
    /// </summary>
    /// <param name="run">Cleanup run</param>
    /// <returns>The DTO</returns>
    public static CleanupRunDto From(AuditCleanupRun run)
        => new(
            run.Id,
            run.JobId,
            run.JobName,
            run.Trigger,
            run.RequestedBy,
            run.Cutoff,
            run.DeletedCount,
            run.Status,
            run.Error,
            run.CreatedAt,
            run.FinishedAt);
}
