using NovaCore.Audit.Application.Features.Cleanups.Commands.SetCleanupJobEnabled;

namespace NovaCore.Audit.API.Endpoints.Cleanups.Admin;

public sealed class EnableCleanupJobEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapPost(
                "/admin/cleanup-jobs/{id:guid}/enable",
                async (
                    [FromRoute] Guid id,
                    [FromServices] ISender sender,
                    CancellationToken ct = default) =>
                {
                    var command = new SetCleanupJobEnabledCommand(id, true);
                    await sender.Send(command, ct);
                    return ApiResponse<Guid>.Ok(id);
                })
            .WithTags("Cleanups (Admin)")
            .RequirePermissions(AuditPermissions.AuditLog.Manage)
            .WithSummary("Audit_EnableCleanupJob")
            .WithDisplayName("Enable Cleanup Job API")
            .Produces<ApiResponse<Guid>>();
    }
}
