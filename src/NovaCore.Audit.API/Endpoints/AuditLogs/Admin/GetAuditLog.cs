using NovaCore.Audit.Application.Features.AuditLogs.DTOs;
using NovaCore.Audit.Application.Features.AuditLogs.Queries.GetAuditLog;

namespace NovaCore.Audit.API.Endpoints.AuditLogs.Admin;

public sealed class GetAuditLogEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Get Audit Log API",
        "",
        "## User story",
        "As an auditor, I open one audit entry to see who did what and which fields changed.",
        "",
        "## Notes",
        "- Requires permission `audit-service:audit-logs:view`.",
        "- Route values: `id`.",
        "- Returns 404 when the entry does not exist or is outside the caller's tenant scope.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/admin/audit-logs/{id:guid}", async (
            [FromRoute] Guid id,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var query = new GetAuditLogQuery(id);
            var response = await sender.Send(query, ct);
            return ApiResponse<AuditLogDto>.Ok(response);
        })
        .WithTags("AuditLogs (Admin)")
        .RequirePermissions(AuditPermissions.AuditLog.View)
        .WithSummary("Audit_GetAuditLog")
        .WithDisplayName("Get Audit Log API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<AuditLogDto>>();
    }
}
