using NovaCore.Audit.Application.Abstractions.Persistence.AuditLogs;
using NovaCore.Audit.Application.Abstractions.Tenancy;
using NovaCore.Audit.Application.Features.AuditLogs.DTOs;

namespace NovaCore.Audit.Application.Features.AuditLogs.Queries.GetAuditLogStatistics;

public sealed class GetAuditLogStatisticsHandler(
    IAuditLogReadService readService,
    ITenantContext tenantContext,
    TimeProvider timeProvider) : IQueryHandler<GetAuditLogStatisticsQuery, AuditLogStatisticsDto>
{
    // Counting the whole log gets slower as it grows
    private const int _defaultDays = 30;

    public async Task<AuditLogStatisticsDto> Handle(
        GetAuditLogStatisticsQuery request,
        CancellationToken ct = default)
    {
        var filter = request.Filter.LimitTo(tenantContext.TenantId);
        if (filter.From is null)
        {
            var until = filter.To ?? timeProvider.GetUtcNow().UtcDateTime;
            filter = filter with { From = until.AddDays(-_defaultDays) };
        }

        return await readService.GetStatisticsAsync(filter, ct);
    }
}
