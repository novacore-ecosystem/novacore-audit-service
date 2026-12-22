using NovaCore.Audit.Application.Features.Cleanups.DTOs;
using NovaCore.Audit.Application.Features.Cleanups.Queries.GetCleanupJob;

namespace NovaCore.Audit.API.Endpoints.Cleanups.Admin;

public sealed class GetCleanupJobEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Get Cleanup Job API",
        "",
        "## User story",
        "As a platform operator, I read one cleanup rule with its schedule and next run.",
        "",
        "## Notes",
        "- Requires permission `audit-service:audit-logs:manage`.",
        "- Route values: `id`.",
        "- Platform operators only.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/admin/cleanup-jobs/{id:guid}", async (
            [FromRoute] Guid id,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var query = new GetCleanupJobQuery(id);
            var response = await sender.Send(query, ct);
            return ApiResponse<CleanupJobDto>.Ok(response);
        })
        .WithTags("Cleanups (Admin)")
        .RequirePermissions(AuditPermissions.AuditLog.Manage)
        .WithSummary("Audit_GetCleanupJob")
        .WithDisplayName("Get Cleanup Job API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<CleanupJobDto>>();
    }
}
