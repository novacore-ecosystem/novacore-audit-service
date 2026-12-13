using NovaCore.Audit.Application.Abstractions.Persistence.AuditLogs;
using NovaCore.Audit.Application.Abstractions.Services;
using NovaCore.Audit.Application.Abstractions.Tenancy;
using NovaCore.Audit.Application.Features.AuditLogs.Common;
using NovaCore.Audit.Application.Features.AuditLogs.DTOs;

namespace NovaCore.Audit.Application.Features.AuditLogs.Queries.ListAuditLogs;

public sealed class ListAuditLogsHandler(
    IAuditLogReadService readService,
    IActorDirectory actorDirectory,
    ITenantContext tenantContext) : IQueryHandler<ListAuditLogsQuery, PaginatedResult<AuditLogListItemDto>>
{
    public async Task<PaginatedResult<AuditLogListItemDto>> Handle(
        ListAuditLogsQuery request,
        CancellationToken ct = default)
    {
        var filter = request.Filter.LimitTo(tenantContext.TenantId);
        var page = await readService.SearchAsync(
            filter,
            request.Page,
            request.PageSize,
            ct);

        var actors = page.Items
            .Select(x => x.Actor);
        var actorIds = ActorNames.DistinctOf(actors);
        var names = await actorDirectory.GetNamesAsync(actorIds, ct);

        var items = page.Items
            .Select(x => x with { ActorName = ActorNames.Find(names, x.Actor) })
            .ToArray();

        return PaginatedResult<AuditLogListItemDto>.Create(
            items,
            page.PageNumber,
            page.PageSize,
            page.TotalCount);
    }
}
