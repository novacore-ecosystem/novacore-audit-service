using NovaCore.Audit.Application.Features.Cleanups.Commands.SetCleanupJobEnabled;

namespace NovaCore.Audit.API.Endpoints.Cleanups;

public sealed class DisableCleanupJobEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/cleanup-jobs/{id:guid}/disable", async (
            [FromRoute] Guid id,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var command = new SetCleanupJobEnabledCommand(id, false);
            await sender.Send(command, ct);
            return ApiResponse<Guid>.Ok(id);
        })
        .WithTags("Cleanups")
        .RequirePermissions(AuditPermissions.AuditLog.Manage)
        .WithSummary("Audit_DisableCleanupJob")
        .WithDisplayName("Disable Cleanup Job API")
        .Produces<ApiResponse<Guid>>();
    }
}
