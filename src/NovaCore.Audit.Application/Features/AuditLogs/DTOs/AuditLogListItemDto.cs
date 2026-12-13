namespace NovaCore.Audit.Application.Features.AuditLogs.DTOs;

public sealed record AuditLogListItemDto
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
    /// <summary>Use case behind the change.</summary>
    public string? BusinessAction { get; init; }
    /// <summary>When the change happened.</summary>
    public DateTime OccurredAt { get; init; }
}
