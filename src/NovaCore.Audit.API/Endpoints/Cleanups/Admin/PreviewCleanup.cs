using NovaCore.Audit.Application.Features.Cleanups.DTOs;
using NovaCore.Audit.Application.Features.Cleanups.Queries.PreviewCleanup;

namespace NovaCore.Audit.API.Endpoints.Cleanups.Admin;

public sealed record PreviewCleanupRequest(
    int RetentionDays,
    string? Service,
    Guid? TenantId,
    string? RootEntityType);

public sealed class PreviewCleanupEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Preview Cleanup API",
        "",
        "## User story",
        "As a platform operator, I see how many entries a rule would delete before saving it.",
        "",
        "## Notes",
        "- Requires permission `audit-service:audit-logs:manage`.",
        "- Platform operators only. Nothing is deleted. `retentionDays` follows the same minimum as a real rule.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/admin/cleanup-jobs/preview", async (
            [FromBody] PreviewCleanupRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var query = new PreviewCleanupQuery(
                request.RetentionDays,
                request.Service,
                request.TenantId,
                request.RootEntityType);
            var response = await sender.Send(query, ct);
            return ApiResponse<CleanupPreviewDto>.Ok(response);
        })
        .WithTags("Cleanups (Admin)")
        .RequirePermissions(AuditPermissions.AuditLog.Manage)
        .WithSummary("Audit_PreviewCleanup")
        .WithDisplayName("Preview Cleanup API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<CleanupPreviewDto>>();
    }
}
