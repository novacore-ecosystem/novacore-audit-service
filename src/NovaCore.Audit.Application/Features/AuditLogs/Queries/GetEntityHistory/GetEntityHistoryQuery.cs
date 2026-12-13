using NovaCore.Audit.Application.Features.AuditLogs.DTOs;

namespace NovaCore.Audit.Application.Features.AuditLogs.Queries.GetEntityHistory;

public sealed record GetEntityHistoryQuery(
    string RootEntityType,
    string RootEntityId,
    int Page,
    int PageSize) : IQuery<PaginatedResult<AuditLogDto>>;
