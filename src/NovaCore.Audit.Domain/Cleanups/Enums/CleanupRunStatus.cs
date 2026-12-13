namespace NovaCore.Audit.Domain.Cleanups.Enums;

public enum CleanupRunStatus
{
    /// <summary>Entries are being deleted.</summary>
    Running,
    /// <summary>Finished without error.</summary>
    Succeeded,
    /// <summary>Stopped by an error.</summary>
    Failed,
}
