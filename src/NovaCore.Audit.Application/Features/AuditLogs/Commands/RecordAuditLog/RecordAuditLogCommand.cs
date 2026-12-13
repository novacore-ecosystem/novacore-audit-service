namespace NovaCore.Audit.Application.Features.AuditLogs.Commands.RecordAuditLog;

public sealed record RecordAuditLogCommand(
    Guid Id,
    string Source,
    Guid? TenantId,
    Guid? AppId,
    string? ActorId,
    AuditIntegrationEvent Event) : ICommand;
