using NovaCore.Audit.Application.Features.AuditLogs.DTOs;
using NovaCore.Audit.Application.Features.AuditLogs.Queries.GetAuditLogFacets;

namespace NovaCore.Audit.API.Endpoints.AuditLogs.Admin;

public sealed class GetAuditLogFacetsEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapGet(
                "/admin/audit-logs/filters",
                async (
                    [FromServices] ISender sender,
                    CancellationToken ct = default) =>
                {
                    var query = new GetAuditLogFacetsQuery();
                    var response = await sender.Send(query, ct);
                    return ApiResponse<AuditLogFacetsDto>.Ok(response);
                })
            .WithTags("AuditLogs (Admin)")
            .RequirePermissions(AuditPermissions.AuditLog.View)
            .WithSummary("Audit_GetAuditLogFacets")
            .WithDisplayName("Get Audit Log Filters API")
            .Produces<ApiResponse<AuditLogFacetsDto>>();
    }
}
