namespace NovaCore.Audit.Application.Features.AuditLogs.DTOs;

public sealed record AuditLogFacetsDto(
    IReadOnlyList<string> Services,
    IReadOnlyList<string> RootEntityTypes);
