using NovaCore.Audit.Application.Features.Cleanups.DTOs;
using NovaCore.Audit.Application.Features.Cleanups.Queries.ListCleanupJobs;

namespace NovaCore.Audit.API.Endpoints.Cleanups.Admin;

public sealed class ListCleanupJobsEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# List Cleanup Jobs API",
        "",
        "## User story",
        "As a platform operator, I list all cleanup rules.",
        "",
        "## Notes",
        "- Requires permission `audit-service:cleanup-jobs:view`.",
        "- Platform operators only.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/admin/cleanup-jobs", async (
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var query = new ListCleanupJobsQuery();
            var response = await sender.Send(query, ct);
            return ApiResponse<IReadOnlyList<CleanupJobDto>>.Ok(response);
        })
        .WithTags("Cleanups (Admin)")
        .RequirePermissions(AuditPermissions.CleanupJob.View)
        .WithSummary("Audit_ListCleanupJobs")
        .WithDisplayName("List Cleanup Jobs API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<IReadOnlyList<CleanupJobDto>>>();
    }
}
