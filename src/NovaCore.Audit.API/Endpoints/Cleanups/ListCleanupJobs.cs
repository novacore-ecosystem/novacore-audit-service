using NovaCore.Audit.Application.Features.Cleanups.DTOs;
using NovaCore.Audit.Application.Features.Cleanups.Queries.ListCleanupJobs;

namespace NovaCore.Audit.API.Endpoints.Cleanups;

public sealed class ListCleanupJobsEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/cleanup-jobs", async (
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var query = new ListCleanupJobsQuery();
            var response = await sender.Send(query, ct);
            return ApiResponse<IReadOnlyList<CleanupJobDto>>.Ok(response);
        })
        .WithTags("Cleanups")
        .RequirePermissions(AuditPermissions.AuditLog.Manage)
        .WithSummary("Audit_ListCleanupJobs")
        .WithDisplayName("List Cleanup Jobs API")
        .Produces<ApiResponse<IReadOnlyList<CleanupJobDto>>>();
    }
}
