using NovaCore.Audit.Application.Features.AuditLogs.DTOs;

namespace NovaCore.Audit.Application.Abstractions.Persistence.AuditLogs;

public interface IAuditLogReadService
{
    /// <summary>
    /// Lists entries without their change trees, newest first.
    /// </summary>
    /// <param name="filter">Filter</param>
    /// <param name="page">Page number from 1</param>
    /// <param name="pageSize">Entries per page</param>
    /// <returns>One page of entries</returns>
    Task<PaginatedResult<AuditLogListItemDto>> SearchAsync(
        AuditLogFilter filter,
        int page,
        int pageSize,
        CancellationToken ct = default);
}
