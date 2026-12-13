using NovaCore.Audit.Domain.Cleanups;

namespace NovaCore.Audit.Application.Features.Cleanups.DTOs;

public sealed record CleanupJobDto
{
    /// <summary>Job id.</summary>
    public Guid Id { get; init; }
    /// <summary>Rule and schedule.</summary>
    public required CleanupJobRule Rule { get; init; }
    /// <summary>Whether the schedule is active.</summary>
    public bool Enabled { get; init; }
    /// <summary>Next scheduled run.</summary>
    public DateTime? NextRunAt { get; init; }
    /// <summary>Last finished run.</summary>
    public DateTime? LastRunAt { get; init; }
    /// <summary>Whether a requested run is waiting or in progress.</summary>
    public bool RunRequested { get; init; }
    /// <summary>Operator who created the job.</summary>
    public string? CreatedBy { get; init; }
    /// <summary>Operator who last changed the job.</summary>
    public string? UpdatedBy { get; init; }
    /// <summary>When the job was created.</summary>
    public DateTime CreatedAt { get; init; }

    /// <summary>
    /// Copies a stored job.
    /// </summary>
    /// <param name="job">Cleanup job</param>
    /// <returns>The DTO</returns>
    public static CleanupJobDto From(AuditCleanupJob job)
        => new()
        {
            Id = job.Id,
            Rule = new CleanupJobRule
            {
                Name = job.Name,
                RetentionDays = job.RetentionDays,
                Service = job.Service,
                TenantId = job.TenantId,
                RootEntityType = job.RootEntityType,
                Schedule = job.Schedule,
            },
            Enabled = job.Enabled,
            NextRunAt = job.NextRunAt,
            LastRunAt = job.LastRunAt,
            RunRequested = job.RunRequestedBy is not null,
            CreatedBy = job.CreatedBy,
            UpdatedBy = job.UpdatedBy,
            CreatedAt = job.CreatedAt,
        };
}
