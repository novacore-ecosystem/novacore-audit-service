namespace NovaCore.Audit.Domain.AuditLogs;

public sealed class AuditLog : Document<Guid>
{
    #region Origin
    /*
        Who and where the change came from.
    */

    /// <summary>Tenant the change belongs to; empty for platform data.</summary>
    public Guid? TenantId { get; init; }
    /// <summary>App the change was made through.</summary>
    public Guid? AppId { get; init; }
    /// <summary>Service that made the change.</summary>
    public string? Service { get; init; }
    /// <summary>Id of the user or process that made the change.</summary>
    public string? Actor { get; init; }
    /// <summary>Id shared by everything one request caused.</summary>
    public string? CorrelationId { get; init; }
    /// <summary>Request details of the change.</summary>
    public AuditLogMetadata? Metadata { get; init; }
    #endregion

    #region Change
    /*
        What changed: the root record, flat so it can be searched, and the whole tree below it.
    */

    /// <summary>Type of the changed root record.</summary>
    public required string RootEntityType { get; init; }
    /// <summary>Id of the changed root record.</summary>
    public required string RootEntityId { get; init; }
    /// <summary>What happened to the root record.</summary>
    public AuditAction RootAction { get; init; }
    /// <summary>Changed root record with its changed children.</summary>
    public required AuditLogNode Root { get; init; }
    /// <summary>When the change happened (UTC).</summary>
    public DateTime OccurredAt { get; init; }
    #endregion
}
