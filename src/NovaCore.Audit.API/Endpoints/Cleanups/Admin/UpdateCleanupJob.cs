using NovaCore.Audit.Application.Features.Cleanups.Commands.UpdateCleanupJob;
using NovaCore.Audit.Application.Features.Cleanups.DTOs;

namespace NovaCore.Audit.API.Endpoints.Cleanups.Admin;

public sealed record UpdateCleanupJobRequest(
    string Name,
    int RetentionDays,
    string? Service,
    Guid? TenantId,
    string? RootEntityType,
    string? Schedule);

public sealed class UpdateCleanupJobEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Update Cleanup Job API",
        "",
        "## User story",
        "As a user with the right permission, I can update cleanup job.",
        "",
        "## Notes",
        "- Requires permission `audit:manage`.",
        "- Route values: `id`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/admin/cleanup-jobs/{id:guid}", async (
            [FromRoute] Guid id,
            [FromBody] UpdateCleanupJobRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var rule = new CleanupJobRule
            {
                Name = request.Name,
                RetentionDays = request.RetentionDays,
                Service = request.Service,
                TenantId = request.TenantId,
                RootEntityType = request.RootEntityType,
                Schedule = request.Schedule,
            };
            var command = new UpdateCleanupJobCommand(id, rule);
            await sender.Send(command, ct);
            return ApiResponse<Guid>.Ok(id);
        })
        .WithTags("Cleanups (Admin)")
        .RequirePermissions(AuditPermissions.AuditLog.Manage)
        .WithSummary("Audit_UpdateCleanupJob")
        .WithDisplayName("Update Cleanup Job API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<Guid>>();
    }
}
