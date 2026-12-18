using NovaCore.Audit.Application.Features.Cleanups.DTOs;
using NovaCore.Audit.Application.Features.Cleanups.Queries.ListCleanupRuns;

namespace NovaCore.Audit.API.Endpoints.Cleanups.Admin;

public sealed class ListCleanupRunsEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# List Cleanup Runs API",
        "",
        "## User story",
        "As a user with the right permission, I can list cleanup runs.",
        "",
        "## Notes",
        "- Requires permission `audit:manage`.",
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
