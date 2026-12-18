using NovaCore.Audit.Application.Features.Cleanups.Commands.SetCleanupJobEnabled;

namespace NovaCore.Audit.API.Endpoints.Cleanups.Admin;

public sealed class DisableCleanupJobEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Disable Cleanup Job API",
        "",
        "## User story",
        "As a user with the right permission, I can disable cleanup job.",
        "",
        "## Notes",
        "- Requires permission `audit:manage`.",
        "- Route values: `id`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/admin/cleanup-jobs/{id:guid}/disable", async (
            [FromRoute] Guid id,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new SetCleanupJobEnabledCommand(id, false);
            await sender.Send(command, ct);
            return ApiResponse<Guid>.Ok(id);
        })
        .WithTags("Cleanups (Admin)")
        .RequirePermissions(AuditPermissions.AuditLog.Manage)
        .WithSummary("Audit_DisableCleanupJob")
        .WithDisplayName("Disable Cleanup Job API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<Guid>>();
    }
}
