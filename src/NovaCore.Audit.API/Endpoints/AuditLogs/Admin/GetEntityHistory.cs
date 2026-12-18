using NovaCore.Audit.Application.Features.AuditLogs.DTOs;
using NovaCore.Audit.Application.Features.AuditLogs.Queries.GetEntityHistory;

namespace NovaCore.Audit.API.Endpoints.AuditLogs.Admin;

public sealed class GetEntityHistoryEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Get Entity History API",
        "",
        "## User story",
        "As a user with the right permission, I can get entity history.",
        "",
        "## Notes",
        "- Requires permission `audit:view`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/admin/audit-logs/history", async (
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
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<PaginatedResult<AuditLogDto>>>();
    }
}
