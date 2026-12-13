namespace NovaCore.Audit.Domain.AuditLogs;

public sealed class AuditLogNode : IDocument
{
    /// <summary>Id of the node inside its tree.</summary>
    public Guid NodeId { get; init; }
    /// <summary>Id of the parent node; empty for the root.</summary>
    public Guid? ParentNodeId { get; init; }
    /// <summary>Distance from the root.</summary>
    public int Depth { get; init; }
    /// <summary>Type of the changed record.</summary>
    public required string EntityType { get; init; }
    /// <summary>Id of the changed record.</summary>
    public required string EntityId { get; init; }
    /// <summary>What happened to the record.</summary>
    public AuditAction Action { get; init; }
    /// <summary>Changed values of the record.</summary>
    public IReadOnlyList<AuditLogChange> Changes { get; init; } = [];
    /// <summary>Changed child records.</summary>
    public IReadOnlyList<AuditLogNode> Children { get; init; } = [];
    /// <summary>Stored fields the type does not declare.</summary>
    public IDictionary<string, object>? ExtraElements { get; set; }
}
