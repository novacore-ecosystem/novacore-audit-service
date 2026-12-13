using NovaCore.Audit.Application.Abstractions.Persistence.AuditLogs;
using NovaCore.Audit.Application.Abstractions.Services;
using NovaCore.Audit.Application.Abstractions.Tenancy;
using NovaCore.Audit.Application.Features.AuditLogs.Common;
using NovaCore.Audit.Application.Features.AuditLogs.DTOs;

namespace NovaCore.Audit.Application.Features.AuditLogs.Queries.GetEntityHistory;

public sealed class GetEntityHistoryHandler(
    IAuditLogReadService readService,
    IActorDirectory actorDirectory,
    ITenantContext tenantContext) : IQueryHandler<GetEntityHistoryQuery, PaginatedResult<AuditLogDto>>
{
    public async Task<PaginatedResult<AuditLogDto>> Handle(
        GetEntityHistoryQuery request,
        CancellationToken ct = default)
    {
        var filter = new AuditLogFilter
        {
            TenantId = tenantContext.TenantId,
            RootEntityType = request.RootEntityType,
            RootEntityId = request.RootEntityId,
        };
        var page = await readService.SearchWithChangesAsync(
            filter,
            request.Page,
            request.PageSize,
            ct);

        var actors = page.Items
            .Select(x => x.Actor);
        var actorIds = ActorNames.DistinctOf(actors);
        var names = await actorDirectory.GetNamesAsync(actorIds, ct);

        var items = page.Items
            .Select(x => AuditLogDto.From(x, ActorNames.Find(names, x.Actor)))
            .ToArray();

        return PaginatedResult<AuditLogDto>.Create(
            items,
            page.PageNumber,
            page.PageSize,
            page.TotalCount);
    }
}
