namespace NovaCore.Audit.Application.Features.AuditLogs.DTOs;

public sealed record AuditLogFilter
{
    /// <summary>Tenant of the change.</summary>
    public Guid? TenantId { get; init; }
    /// <summary>App of the change.</summary>
    public Guid? AppId { get; init; }
    /// <summary>Service that made the change.</summary>
    public string? Service { get; init; }
    /// <summary>Type of the root record.</summary>
    public string? RootEntityType { get; init; }
    /// <summary>Id of the root record.</summary>
    public string? RootEntityId { get; init; }
    /// <summary>What happened to the root record.</summary>
    public AuditAction? Action { get; init; }
    /// <summary>Who made the change.</summary>
    public string? Actor { get; init; }
    /// <summary>Id of the request behind the change.</summary>
    public string? CorrelationId { get; init; }
    /// <summary>Earliest time of the change.</summary>
    public DateTime? From { get; init; }
    /// <summary>Latest time of the change.</summary>
    public DateTime? To { get; init; }

    /// <summary>
    /// Narrows the filter to the tenant of the caller.
    /// </summary>
    /// <param name="tenantId">Tenant of the caller; empty leaves the filter as it is</param>
    /// <returns>The filter</returns>
    public AuditLogFilter LimitTo(Guid? tenantId)
        => tenantId is null
            ? this
            : this with { TenantId = tenantId };
}
