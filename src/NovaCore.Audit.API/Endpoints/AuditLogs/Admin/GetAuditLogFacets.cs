using NovaCore.Audit.Application.Features.AuditLogs.DTOs;
using NovaCore.Audit.Application.Features.AuditLogs.Queries.GetAuditLogFacets;

namespace NovaCore.Audit.API.Endpoints.AuditLogs.Admin;

public sealed class GetAuditLogFacetsEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Get Audit Log Filters API",
        "",
        "## User story",
        "As an auditor, I load the distinct services, entity types and actions to fill my filter dropdowns.",
        "",
        "## Notes",
        "- Requires permission `audit-service:audit-logs:view`.",
        "- Use the returned values as inputs of the list and statistics filters.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/admin/audit-logs/filters", async (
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
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<AuditLogFacetsDto>>();
    }
}
