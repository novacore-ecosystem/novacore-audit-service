using NovaCore.Audit.Application.Abstractions.Persistence.Cleanups;
using NovaCore.Audit.Application.Abstractions.Tenancy;
using NovaCore.Audit.Application.Common;
using NovaCore.Audit.Application.Features.Cleanups.DTOs;

namespace NovaCore.Audit.Application.Features.Cleanups.Queries.ListCleanupJobs;

public sealed class ListCleanupJobsHandler(
    ICleanupJobReadService readService,
    ITenantContext tenantContext) : IQueryHandler<ListCleanupJobsQuery, IReadOnlyList<CleanupJobDto>>
{
    public async Task<IReadOnlyList<CleanupJobDto>> Handle(
        ListCleanupJobsQuery request,
        CancellationToken ct = default)
    {
        tenantContext.EnsurePlatformOperator();

        var jobs = await readService.ListAsync(ct);

        return [.. jobs.Select(CleanupJobDto.From)];
    }
}
