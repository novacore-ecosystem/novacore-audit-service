using NovaCore.Audit.Application.Features.Cleanups.DTOs;
using NovaCore.Audit.Application.Features.Cleanups.Queries.ListCleanupRuns;

namespace NovaCore.Audit.API.Endpoints.Cleanups.Admin;

public sealed class ListCleanupRunsEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# List Cleanup Runs API",
        "",
        "## User story",
        "As a platform operator, I review past cleanup runs and how many entries each deleted.",
        "",
        "## Notes",
        "- Requires permission `audit-service:audit-logs:manage`.",
        "- Platform operators only. Filter with `jobId` for one rule. `page` starts at 1, `pageSize` is 1 to 100.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/admin/cleanup-runs", async (
            [FromQuery] Guid? jobId,
            [FromQuery] int? page,
            [FromQuery] int? pageSize,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var query = new ListCleanupRunsQuery(
                jobId,
                page ?? 1,
                pageSize ?? 20);
            var response = await sender.Send(query, ct);
            return ApiResponse<PaginatedResult<CleanupRunDto>>.Ok(response);
        })
        .WithTags("Cleanups (Admin)")
        .RequirePermissions(AuditPermissions.AuditLog.Manage)
        .WithSummary("Audit_ListCleanupRuns")
        .WithDisplayName("List Cleanup Runs API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<PaginatedResult<CleanupRunDto>>>();
    }
}
