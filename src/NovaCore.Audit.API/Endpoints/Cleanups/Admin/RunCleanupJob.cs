using NovaCore.Audit.Application.Features.Cleanups.Commands.RunCleanupJob;

namespace NovaCore.Audit.API.Endpoints.Cleanups.Admin;

public sealed class RunCleanupJobEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPost(
                "/admin/cleanup-jobs/{id:guid}/run",
                async (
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
            .Produces<ApiResponse<Guid>>();
    }
}
