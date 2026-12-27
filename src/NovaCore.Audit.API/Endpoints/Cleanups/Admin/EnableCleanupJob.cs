using NovaCore.Audit.Application.Features.Cleanups.Commands.SetCleanupJobEnabled;

namespace NovaCore.Audit.API.Endpoints.Cleanups.Admin;

public sealed class EnableCleanupJobEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Enable Cleanup Job API",
        "",
        "## User story",
        "As a platform operator, I resume a paused cleanup rule.",
        "",
        "## Notes",
        "- Requires permission `audit-service:cleanup-jobs:update`.",
        "- Route values: `id`.",
        "- Platform operators only.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/admin/cleanup-jobs/{id:guid}/enable", async (
            [FromRoute] Guid id,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new SetCleanupJobEnabledCommand(id, true);
            await sender.Send(command, ct);
            return ApiResponse<Guid>.Ok(id);
        })
        .WithTags("Cleanups (Admin)")
        .RequirePermissions(AuditPermissions.CleanupJob.Update)
        .WithSummary("Audit_EnableCleanupJob")
        .WithDisplayName("Enable Cleanup Job API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<Guid>>();
    }
}
