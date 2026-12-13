using NovaCore.Audit.Application.Abstractions.Persistence.AuditLogs;
using NovaCore.Audit.Application.Abstractions.Tenancy;
using NovaCore.Audit.Application.Common;
using NovaCore.Audit.Application.Features.AuditLogs.DTOs;

namespace NovaCore.Audit.Application.Features.AuditLogs.Queries.GetAuditStorage;

public sealed class GetAuditStorageHandler(
    IAuditLogReadService readService,
    ITenantContext tenantContext) : IQueryHandler<GetAuditStorageQuery, AuditStorageDto>
{
    public async Task<AuditStorageDto> Handle(
        GetAuditStorageQuery request,
        CancellationToken ct = default)
    {
        tenantContext.EnsurePlatformOperator();

        return await readService.GetStorageAsync(ct);
    }
}
