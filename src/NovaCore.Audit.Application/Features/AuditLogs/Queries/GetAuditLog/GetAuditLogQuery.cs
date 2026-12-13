using NovaCore.Audit.Application.Features.AuditLogs.DTOs;

namespace NovaCore.Audit.Application.Features.AuditLogs.Queries.GetAuditLog;

public sealed record GetAuditLogQuery(Guid Id) : IQuery<AuditLogDto>;
