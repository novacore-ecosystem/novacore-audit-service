using NovaCore.Audit.Application.Features.AuditLogs.DTOs;

namespace NovaCore.Audit.Application.Features.AuditLogs.Queries.ListAuditLogs;

public sealed record ListAuditLogsQuery(
    AuditLogFilter Filter,
    int Page,
    int PageSize) : IQuery<PaginatedResult<AuditLogListItemDto>>;
