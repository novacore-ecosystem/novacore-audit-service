using NovaCore.Audit.Application.Features.Cleanups.DTOs;
using NovaCore.Audit.Application.Features.Cleanups.Queries.GetCleanupJob;

namespace NovaCore.Audit.API.Endpoints.Cleanups.Admin;

public sealed class GetCleanupJobEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Get Cleanup Job API",
        "",
        "## User story",
        "As a user with the right permission, I can get cleanup job.",
        "",
        "## Notes",
        "- Requires permission `audit:manage`.",
        "- Route values: `id`.",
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
