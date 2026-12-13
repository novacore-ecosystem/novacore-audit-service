namespace NovaCore.Audit.Application.Features.Cleanups.Common;

public sealed class CleanupSettings
{
    /// <summary>Configuration section name.</summary>
    public const string Section = "Cleanup";

    /// <summary>Whether cleanup jobs run.</summary>
    public bool Enabled { get; set; } = true;
    /// <summary>Shortest retention a job may use, in days.</summary>
    public int MinimumRetentionDays { get; set; } = 30;
    /// <summary>Entries deleted per database call.</summary>
    public int BatchSize { get; set; } = 1000;
    /// <summary>Entries one run deletes before it yields to the next run.</summary>
    public int MaxDeletesPerRun { get; set; } = 500_000;
}
