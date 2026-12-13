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

    /// <summary>
    /// Finds one entry with its change tree.
    /// </summary>
    /// <param name="id">Entry id</param>
    /// <param name="tenantId">Tenant the entry must belong to; empty for any</param>
    /// <returns>The entry, or null when it is not visible</returns>
    Task<AuditLog?> FindAsync(
        Guid id,
        Guid? tenantId,
        CancellationToken ct = default);

    /// <summary>
    /// Lists entries with their change trees, newest first.
    /// </summary>
    /// <param name="filter">Filter</param>
    /// <param name="page">Page number from 1</param>
    /// <param name="pageSize">Entries per page</param>
    /// <returns>One page of entries</returns>
    Task<PaginatedResult<AuditLog>> SearchWithChangesAsync(
        AuditLogFilter filter,
        int page,
        int pageSize,
        CancellationToken ct = default);

    /// <summary>
    /// Lists the values entries can be filtered by.
    /// </summary>
    /// <param name="tenantId">Tenant to look at; empty for all</param>
    /// <returns>The values</returns>
    Task<AuditLogFacetsDto> GetFacetsAsync(
        Guid? tenantId,
        CancellationToken ct = default);

    /// <summary>
    /// Counts the entries matching a filter by action, service, record type and day.
    /// </summary>
    /// <param name="filter">Filter</param>
    /// <returns>The counts</returns>
    Task<AuditLogStatisticsDto> GetStatisticsAsync(
        AuditLogFilter filter,
        CancellationToken ct = default);

    /// <summary>
    /// Measures how much room the whole log takes.
    /// </summary>
    /// <returns>Size and age of the log</returns>
    Task<AuditStorageDto> GetStorageAsync(CancellationToken ct = default);
}
