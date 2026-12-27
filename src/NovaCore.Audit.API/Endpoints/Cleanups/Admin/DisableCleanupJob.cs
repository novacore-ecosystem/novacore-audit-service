using NovaCore.Audit.Application.Features.Cleanups.Commands.SetCleanupJobEnabled;

namespace NovaCore.Audit.API.Endpoints.Cleanups.Admin;

public sealed class DisableCleanupJobEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Disable Cleanup Job API",
        "",
        "## User story",
        "As a platform operator, I pause a cleanup rule so its schedule stops firing.",
        "",
        "## Notes",
        "- Requires permission `audit-service:cleanup-jobs:update`.",
        "- Route values: `id`.",
        "- Platform operators only. The rule keeps its settings and can be enabled again.",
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
        .RequirePermissions(AuditPermissions.CleanupJob.Update)
        .WithSummary("Audit_DisableCleanupJob")
        .WithDisplayName("Disable Cleanup Job API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<Guid>>();
    }
}
