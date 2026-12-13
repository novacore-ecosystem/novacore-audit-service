using NovaCore.Audit.Application.Abstractions.Persistence.AuditLogs;
using NovaCore.Audit.Application.Abstractions.Tenancy;
using NovaCore.Audit.Application.Features.AuditLogs.DTOs;

namespace NovaCore.Audit.Application.Features.AuditLogs.Queries.GetAuditLogFacets;

public sealed class GetAuditLogFacetsHandler(
    IAuditLogReadService readService,
    ITenantContext tenantContext) : IQueryHandler<GetAuditLogFacetsQuery, AuditLogFacetsDto>
{
    public async Task<AuditLogFacetsDto> Handle(
        GetAuditLogFacetsQuery request,
        CancellationToken ct = default)
    {
        return await readService.GetFacetsAsync(tenantContext.TenantId, ct);
    }
}
