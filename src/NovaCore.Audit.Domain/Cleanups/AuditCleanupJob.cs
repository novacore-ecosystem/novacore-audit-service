namespace NovaCore.Audit.Domain.Cleanups;

public sealed class AuditCleanupJob : Document<Guid>
{
    #region Rule
    /*
        Which entries the job deletes: everything older than the retention that matches the filters.
    */

    /// <summary>Name shown to operators.</summary>
    public required string Name { get; set; }
    /// <summary>Days an entry is kept.</summary>
    public int RetentionDays { get; set; }
    /// <summary>Only entries of this service.</summary>
    public string? Service { get; set; }
    /// <summary>Only entries of this tenant.</summary>
    public Guid? TenantId { get; set; }
    /// <summary>Only entries of this root record type.</summary>
    public string? RootEntityType { get; set; }
    #endregion

    #region Scheduling
    /*
        When the job runs: on its cron schedule, or once when an operator asks for it.
    */

    /// <summary>Cron expression in UTC; empty for a job run only on request.</summary>
    public string? Schedule { get; set; }
    /// <summary>Whether the schedule is active.</summary>
    public bool Enabled { get; set; }
    /// <summary>Next scheduled run (UTC).</summary>
    public DateTime? NextRunAt { get; set; }
    /// <summary>Operator waiting for a run.</summary>
    public string? RunRequestedBy { get; set; }
    /// <summary>Last finished run (UTC).</summary>
    public DateTime? LastRunAt { get; set; }
    #endregion

    #region Ownership
    /*
        Operators who created and last changed the job.
    */

    /// <summary>Operator who created the job.</summary>
    public string? CreatedBy { get; init; }
    /// <summary>Operator who last changed the job.</summary>
    public string? UpdatedBy { get; set; }
    #endregion

    /// <summary>
    /// Gets the time entries must be older than to be deleted.
    /// </summary>
    /// <param name="now">Current time in UTC</param>
    /// <returns>The cutoff</returns>
    public DateTime CutoffAt(DateTime now) => now.AddDays(-RetentionDays);

    /// <summary>
    /// Whether the job has to run now.
    /// </summary>
    /// <param name="now">Current time in UTC</param>
    /// <returns>True when a run is requested or the schedule is due</returns>
    public bool IsDue(DateTime now) => RunRequestedBy is not null || (Enabled && NextRunAt <= now);
}
