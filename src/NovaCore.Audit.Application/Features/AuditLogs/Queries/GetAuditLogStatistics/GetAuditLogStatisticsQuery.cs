using NovaCore.Audit.Application.Features.AuditLogs.DTOs;

namespace NovaCore.Audit.Application.Features.AuditLogs.Queries.GetAuditLogStatistics;

public sealed record GetAuditLogStatisticsQuery(
    AuditLogFilter Filter) : IQuery<AuditLogStatisticsDto>;
