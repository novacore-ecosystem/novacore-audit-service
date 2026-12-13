using NovaCore.Audit.Domain.Cleanups.Enums;

namespace NovaCore.Audit.Domain.Cleanups;

public sealed class AuditCleanupRun : Document<Guid>
{
    #region Cause
    /*
        The job behind the run and who or what started it; the name is copied so history outlives the job.
    */

    /// <summary>Job that ran.</summary>
    public Guid JobId { get; init; }
    /// <summary>Name of the job when it ran.</summary>
    public required string JobName { get; init; }
    /// <summary>What started the run.</summary>
    public CleanupTrigger Trigger { get; init; }
    /// <summary>Operator who asked for the run.</summary>
    public string? RequestedBy { get; init; }
    #endregion

    #region Result
    /*
        What the run deleted and how it ended.
    */

    /// <summary>Entries older than this were deleted (UTC).</summary>
    public DateTime Cutoff { get; init; }
    /// <summary>Number of deleted entries.</summary>
    public long DeletedCount { get; set; }
    /// <summary>State of the run.</summary>
    public CleanupRunStatus Status { get; set; }
    /// <summary>Why the run failed.</summary>
    public string? Error { get; set; }
    /// <summary>When the run ended (UTC).</summary>
    public DateTime? FinishedAt { get; set; }
    #endregion
}
