namespace NovaCore.Audit.Application.Features.AuditLogs.DTOs;

public sealed record AuditMetadataDto(
    string? ClientIp,
    string? UserAgent,
    string? BusinessAction,
    string? Reason,
    string? RequestPath,
    string? TraceId)
{
    /// <summary>
    /// Copies stored request details.
    /// </summary>
    /// <param name="metadata">Stored details</param>
    /// <returns>The DTO, or null when there are none</returns>
    public static AuditMetadataDto? From(AuditLogMetadata? metadata)
        => metadata is null
            ? null
            : new(
                metadata.ClientIp,
                metadata.UserAgent,
                metadata.BusinessAction,
                metadata.Reason,
                metadata.RequestPath,
                metadata.TraceId);
}
