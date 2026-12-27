using NovaCore.Audit.Application.Features.Cleanups.Commands.DeleteCleanupJob;

namespace NovaCore.Audit.API.Endpoints.Cleanups.Admin;

public sealed class DeleteCleanupJobEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Delete Cleanup Job API",
        "",
        "## User story",
        "As a platform operator, I remove a cleanup rule I no longer need.",
        "",
        "## Notes",
        "- Requires permission `audit-service:cleanup-jobs:delete`.",
        "- Route values: `id`.",
        "- Platform operators only. Past runs stay in the run history.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapDelete("/admin/cleanup-jobs/{id:guid}", async (
            [FromRoute] Guid id,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new DeleteCleanupJobCommand(id);
            await sender.Send(command, ct);
            return ApiResponse<Guid>.Ok(id);
        })
        .WithTags("Cleanups (Admin)")
        .RequirePermissions(AuditPermissions.CleanupJob.Delete)
        .WithSummary("Audit_DeleteCleanupJob")
        .WithDisplayName("Delete Cleanup Job API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<Guid>>();
    }
}
