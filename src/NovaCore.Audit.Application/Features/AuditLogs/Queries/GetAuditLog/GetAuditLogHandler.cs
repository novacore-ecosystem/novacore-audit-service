using NovaCore.Audit.Application.Abstractions.Persistence.AuditLogs;
using NovaCore.Audit.Application.Abstractions.Services;
using NovaCore.Audit.Application.Abstractions.Tenancy;
using NovaCore.Audit.Application.Features.AuditLogs.Common;
using NovaCore.Audit.Application.Features.AuditLogs.DTOs;

namespace NovaCore.Audit.Application.Features.AuditLogs.Queries.GetAuditLog;

public sealed class GetAuditLogHandler(
    IAuditLogReadService readService,
    IActorDirectory actorDirectory,
    ITenantContext tenantContext) : IQueryHandler<GetAuditLogQuery, AuditLogDto>
{
    public async Task<AuditLogDto> Handle(
        GetAuditLogQuery request,
        CancellationToken ct = default)
    {
        var entry = await readService.FindAsync(
            request.Id,
            tenantContext.TenantId,
            ct)
            ?? throw new NotFoundException(nameof(AuditLog), request.Id);

        var actorIds = ActorNames.DistinctOf([entry.Actor]);
        var names = await actorDirectory.GetNamesAsync(actorIds, ct);

        var actorName = ActorNames.Find(names, entry.Actor);

        return AuditLogDto.From(entry, actorName);
    }
}
