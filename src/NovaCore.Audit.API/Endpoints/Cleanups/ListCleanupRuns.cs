using NovaCore.Audit.Application.Features.Cleanups.DTOs;
using NovaCore.Audit.Application.Features.Cleanups.Queries.ListCleanupRuns;

namespace NovaCore.Audit.API.Endpoints.Cleanups;

public sealed class ListCleanupRunsEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/cleanup-runs", async (
            [FromQuery] Guid? jobId,
            [FromQuery] int? page,
            [FromQuery] int? pageSize,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var query = new ListCleanupRunsQuery(
                jobId,
                page ?? 1,
                pageSize ?? 20);
            var response = await sender.Send(query, ct);
            return ApiResponse<PaginatedResult<CleanupRunDto>>.Ok(response);
        })
        .WithTags("Cleanups")
        .RequirePermissions(AuditPermissions.AuditLog.Manage)
        .WithSummary("Audit_ListCleanupRuns")
        .WithDisplayName("List Cleanup Runs API")
        .Produces<ApiResponse<PaginatedResult<CleanupRunDto>>>();
    }
}
