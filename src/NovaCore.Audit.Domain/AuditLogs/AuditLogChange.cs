namespace NovaCore.Audit.Domain.AuditLogs;

public sealed class AuditLogChange : IDocument
{
    /// <summary>Name of the changed property.</summary>
    public required string PropertyName { get; init; }
    /// <summary>Value before the change.</summary>
    public string? OldValue { get; init; }
    /// <summary>Value after the change.</summary>
    public string? NewValue { get; init; }
    /// <summary>Stored fields the type does not declare.</summary>
    public IDictionary<string, object>? ExtraElements { get; set; }
}
