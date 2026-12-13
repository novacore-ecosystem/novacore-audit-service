using NovaCore.Audit.Application.Features.AuditLogs.DTOs;

namespace NovaCore.Audit.Application.Features.AuditLogs.Queries.GetAuditStorage;

public sealed record GetAuditStorageQuery : IQuery<AuditStorageDto>;
