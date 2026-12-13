namespace NovaCore.Audit.Domain.Cleanups.Enums;

public enum CleanupTrigger
{
    /// <summary>Started by the schedule of the job.</summary>
    Schedule,
    /// <summary>Asked for by an operator.</summary>
    Manual,
}
