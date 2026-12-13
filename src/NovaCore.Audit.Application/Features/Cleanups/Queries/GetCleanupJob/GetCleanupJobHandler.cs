using NovaCore.Audit.Application.Abstractions.Persistence.Cleanups;
using NovaCore.Audit.Application.Abstractions.Tenancy;
using NovaCore.Audit.Application.Common;
using NovaCore.Audit.Application.Features.Cleanups.DTOs;
using NovaCore.Audit.Domain.Cleanups;

namespace NovaCore.Audit.Application.Features.Cleanups.Queries.GetCleanupJob;

public sealed class GetCleanupJobHandler(
    ICleanupJobReadService readService,
    ITenantContext tenantContext) : IQueryHandler<GetCleanupJobQuery, CleanupJobDto>
{
    public async Task<CleanupJobDto> Handle(
        GetCleanupJobQuery request,
        CancellationToken ct = default)
    {
        tenantContext.EnsurePlatformOperator();

        var job = await readService.FindAsync(request.Id, ct)
            ?? throw new NotFoundException(nameof(AuditCleanupJob), request.Id);

        return CleanupJobDto.From(job);
    }
}
