using NovaCore.Audit.Application.Features.AuditLogs.DTOs;
using NovaCore.Audit.Application.Features.AuditLogs.Queries.GetEntityHistory;

namespace NovaCore.Audit.API.Endpoints.AuditLogs.Admin;

public sealed class GetEntityHistoryEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapGet(
                "/admin/audit-logs/history",
                async (
                    [FromQuery] string rootType,
                    [FromQuery] string rootId,
                    [FromQuery] int? page,
                    [FromQuery] int? pageSize,
                    [FromServices] ISender sender,
                    CancellationToken ct = default) =>
                {
                    var query = new GetEntityHistoryQuery(
                        rootType,
                        rootId,
                        page ?? 1,
                        pageSize ?? 20);
                    var response = await sender.Send(query, ct);
                    return ApiResponse<PaginatedResult<AuditLogDto>>.Ok(response);
                })
            .WithTags("AuditLogs (Admin)")
            .RequirePermissions(AuditPermissions.AuditLog.View)
            .WithSummary("Audit_GetEntityHistory")
            .WithDisplayName("Get Entity History API")
            .Produces<ApiResponse<PaginatedResult<AuditLogDto>>>();
    }
}
