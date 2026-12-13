using NovaCore.Audit.Application.Abstractions.Persistence.AuditLogs;
using NovaCore.Audit.Application.Abstractions.Tenancy;
using NovaCore.Audit.Application.Common;
using NovaCore.Audit.Application.Features.Cleanups.Common;
using NovaCore.Audit.Application.Features.Cleanups.DTOs;

namespace NovaCore.Audit.Application.Features.Cleanups.Queries.PreviewCleanup;

public sealed class PreviewCleanupHandler(
    IAuditLogPurgeService purgeService,
    ITenantContext tenantContext,
    TimeProvider timeProvider) : IQueryHandler<PreviewCleanupQuery, CleanupPreviewDto>
{
    public async Task<CleanupPreviewDto> Handle(
        PreviewCleanupQuery request,
        CancellationToken ct = default)
    {
        tenantContext.EnsurePlatformOperator();

        var now = timeProvider.GetUtcNow().UtcDateTime;
        var criteria = new AuditPurgeCriteria(
            now.AddDays(-request.RetentionDays),
            CleanupText.Optional(request.Service),
            request.TenantId,
            CleanupText.Optional(request.RootEntityType));

        var count = await purgeService.CountAsync(criteria, ct);
        var oldest = await purgeService.FindOldestAsync(criteria, ct);

        return new CleanupPreviewDto(
            criteria.Before,
            count,
            oldest);
    }
}
