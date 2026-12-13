using NovaCore.Audit.Application.Features.Cleanups.Commands.UpdateCleanupJob;
using NovaCore.Audit.Application.Features.Cleanups.DTOs;

namespace NovaCore.Audit.API.Endpoints.Cleanups;

public sealed record UpdateCleanupJobRequest(
    string Name,
    int RetentionDays,
    string? Service,
    Guid? TenantId,
    string? RootEntityType,
    string? Schedule);

public sealed class UpdateCleanupJobEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/cleanup-jobs/{id:guid}", async (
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
        .WithTags("Cleanups")
        .RequirePermissions(AuditPermissions.AuditLog.Manage)
        .WithSummary("Audit_UpdateCleanupJob")
        .WithDisplayName("Update Cleanup Job API")
        .Produces<ApiResponse<Guid>>();
    }
}
