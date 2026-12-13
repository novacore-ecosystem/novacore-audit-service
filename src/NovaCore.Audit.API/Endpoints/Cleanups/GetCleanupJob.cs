using NovaCore.Audit.Application.Features.Cleanups.DTOs;
using NovaCore.Audit.Application.Features.Cleanups.Queries.GetCleanupJob;

namespace NovaCore.Audit.API.Endpoints.Cleanups;

public sealed class GetCleanupJobEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/cleanup-jobs/{id:guid}", async (
            [FromRoute] Guid id,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var query = new GetCleanupJobQuery(id);
            var response = await sender.Send(query, ct);
            return ApiResponse<CleanupJobDto>.Ok(response);
        })
        .WithTags("Cleanups")
        .RequirePermissions(AuditPermissions.AuditLog.Manage)
        .WithSummary("Audit_GetCleanupJob")
        .WithDisplayName("Get Cleanup Job API")
        .Produces<ApiResponse<CleanupJobDto>>();
    }
}
