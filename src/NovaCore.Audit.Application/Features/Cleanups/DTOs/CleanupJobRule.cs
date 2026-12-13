namespace NovaCore.Audit.Application.Features.Cleanups.DTOs;

public sealed record CleanupJobRule
{
    /// <summary>Name shown to operators.</summary>
    public required string Name { get; init; }
    /// <summary>Days an entry is kept.</summary>
    public int RetentionDays { get; init; }
    /// <summary>Only entries of this service.</summary>
    public string? Service { get; init; }
    /// <summary>Only entries of this tenant.</summary>
    public Guid? TenantId { get; init; }
    /// <summary>Only entries of this root record type.</summary>
    public string? RootEntityType { get; init; }
    /// <summary>Cron expression in UTC; empty runs on request only.</summary>
    public string? Schedule { get; init; }
}
