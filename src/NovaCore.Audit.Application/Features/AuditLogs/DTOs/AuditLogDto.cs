namespace NovaCore.Audit.Application.Features.AuditLogs.DTOs;

public sealed record AuditLogDto
{
    /// <summary>Entry id.</summary>
    public Guid Id { get; init; }
    /// <summary>Tenant of the change.</summary>
    public Guid? TenantId { get; init; }
    /// <summary>App of the change.</summary>
    public Guid? AppId { get; init; }
    /// <summary>Service that made the change.</summary>
    public string? Service { get; init; }
    /// <summary>Type of the root record.</summary>
    public required string RootEntityType { get; init; }
    /// <summary>Id of the root record.</summary>
    public required string RootEntityId { get; init; }
    /// <summary>What happened to the root record.</summary>
    public AuditAction RootAction { get; init; }
    /// <summary>Who made the change.</summary>
    public string? Actor { get; init; }
    /// <summary>Display name of the actor.</summary>
    public string? ActorName { get; init; }
    /// <summary>Id of the request behind the change.</summary>
    public string? CorrelationId { get; init; }
    /// <summary>Request details of the change.</summary>
    public AuditMetadataDto? Metadata { get; init; }
    /// <summary>Changed root record with its changed children.</summary>
    public required AuditNodeDto Root { get; init; }
    /// <summary>When the change happened.</summary>
    public DateTime OccurredAt { get; init; }
    /// <summary>When the entry was stored.</summary>
    public DateTime RecordedAt { get; init; }

    /// <summary>
    /// Copies a stored entry.
    /// </summary>
    /// <param name="entry">Audit log entry</param>
    /// <param name="actorName">Display name of the actor</param>
    /// <returns>The DTO</returns>
    public static AuditLogDto From(
        AuditLog entry,
        string? actorName)
        => new()
        {
            Id = entry.Id,
            TenantId = entry.TenantId,
            AppId = entry.AppId,
            Service = entry.Service,
            RootEntityType = entry.RootEntityType,
            RootEntityId = entry.RootEntityId,
            RootAction = entry.RootAction,
            Actor = entry.Actor,
            ActorName = actorName,
            CorrelationId = entry.CorrelationId,
            Metadata = AuditMetadataDto.From(entry.Metadata),
            Root = AuditNodeDto.From(entry.Root),
            OccurredAt = entry.OccurredAt,
            RecordedAt = entry.CreatedAt,
        };
}
