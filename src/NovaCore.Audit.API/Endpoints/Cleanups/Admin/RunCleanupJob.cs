using NovaCore.Audit.Application.Features.Cleanups.Commands.RunCleanupJob;

namespace NovaCore.Audit.API.Endpoints.Cleanups.Admin;

public sealed class RunCleanupJobEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Run Cleanup Job API",
        "",
        "## User story",
        "As a platform operator, I start a cleanup rule right now.",
        "",
        "## Notes",
        "- Requires permission `audit-service:audit-logs:manage`.",
        "- Route values: `id`.",
        "- Platform operators only. Returns 202 Accepted: the run executes in the background, follow it in the run history.",
        "- Fails with 409 when cleanup is turned off in the service settings.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/admin/cleanup-jobs/{id:guid}/run", async (
            [FromRoute] Guid id,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new RunCleanupJobCommand(id);
            await sender.Send(command, ct);
            return ApiResponse<Guid>.Accepted(id);
        })
        .WithTags("Cleanups (Admin)")
        .RequirePermissions(AuditPermissions.AuditLog.Manage)
        .WithSummary("Audit_RunCleanupJob")
        .WithDisplayName("Run Cleanup Job API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<Guid>>();
    }
}
