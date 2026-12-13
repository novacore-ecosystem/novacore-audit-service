using NovaCore.Audit.Application.Abstractions.Persistence.Cleanups;
using NovaCore.Audit.Application.Abstractions.Tenancy;
using NovaCore.Audit.Application.Common;
using NovaCore.Audit.Application.Features.Cleanups.DTOs;

namespace NovaCore.Audit.Application.Features.Cleanups.Queries.ListCleanupRuns;

public sealed class ListCleanupRunsHandler(
    ICleanupRunReadService readService,
    ITenantContext tenantContext) : IQueryHandler<ListCleanupRunsQuery, PaginatedResult<CleanupRunDto>>
{
    public async Task<PaginatedResult<CleanupRunDto>> Handle(
        ListCleanupRunsQuery request,
        CancellationToken ct = default)
    {
        tenantContext.EnsurePlatformOperator();

        var page = await readService.SearchAsync(
            request.JobId,
            request.Page,
            request.PageSize,
            ct);

        var items = page.Items
            .Select(CleanupRunDto.From)
            .ToArray();

        return PaginatedResult<CleanupRunDto>.Create(
            items,
            page.PageNumber,
            page.PageSize,
            page.TotalCount);
    }
}
