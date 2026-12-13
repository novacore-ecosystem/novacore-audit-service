namespace NovaCore.Audit.Domain.AuditLogs;

public sealed class AuditLogMetadata : IDocument
{
    /// <summary>Address of the caller.</summary>
    public string? ClientIp { get; init; }
    /// <summary>Client the caller used.</summary>
    public string? UserAgent { get; init; }
    /// <summary>Use case behind the change.</summary>
    public string? BusinessAction { get; init; }
    /// <summary>Reason given for the change.</summary>
    public string? Reason { get; init; }
    /// <summary>Route of the request.</summary>
    public string? RequestPath { get; init; }
    /// <summary>Id of the trace of the request.</summary>
    public string? TraceId { get; init; }
    /// <summary>Stored fields the type does not declare.</summary>
    public IDictionary<string, object>? ExtraElements { get; set; }
}
