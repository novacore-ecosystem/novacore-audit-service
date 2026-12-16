using NovaCore.Audit.Application.Features.Cleanups.Commands.DeleteCleanupJob;

namespace NovaCore.Audit.API.Endpoints.Cleanups.Admin;

public sealed class DeleteCleanupJobEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapDelete(
                "/admin/cleanup-jobs/{id:guid}",
                async (
                    [FromRoute] Guid id,
                    [FromServices] ISender sender,
                    CancellationToken ct = default) =>
                {
                    var command = new DeleteCleanupJobCommand(id);
                    await sender.Send(command, ct);
                    return ApiResponse<Guid>.Ok(id);
                })
            .WithTags("Cleanups (Admin)")
            .RequirePermissions(AuditPermissions.AuditLog.Manage)
            .WithSummary("Audit_DeleteCleanupJob")
            .WithDisplayName("Delete Cleanup Job API")
            .Produces<ApiResponse<Guid>>();
    }
}
