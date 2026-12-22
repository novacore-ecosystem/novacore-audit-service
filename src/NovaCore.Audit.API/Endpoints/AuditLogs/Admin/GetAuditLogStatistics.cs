using NovaCore.Audit.Application.Features.AuditLogs.DTOs;
using NovaCore.Audit.Application.Features.AuditLogs.Queries.GetAuditLogStatistics;

namespace NovaCore.Audit.API.Endpoints.AuditLogs.Admin;

public sealed class GetAuditLogStatisticsEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Get Audit Log Statistics API",
        "",
        "## User story",
        "As an auditor, I see counts of audit entries for a period to spot unusual activity.",
        "",
        "## Notes",
        "- Requires permission `audit-service:audit-logs:view`.",
        "- All filters are optional; `from` and `to` are UTC date-times.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/admin/audit-logs/statistics", async (
            [FromQuery] Guid? tenantId,
            [FromQuery] string? service,
            [FromQuery] string? rootType,
            [FromQuery] DateTime? from,
            [FromQuery] DateTime? to,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var filter = new AuditLogFilter
            {
                TenantId = tenantId,
                Service = service,
                RootEntityType = rootType,
                From = from,
                To = to,
            };
            var query = new GetAuditLogStatisticsQuery(filter);
            var response = await sender.Send(query, ct);
            return ApiResponse<AuditLogStatisticsDto>.Ok(response);
        })
        .WithTags("AuditLogs (Admin)")
        .RequirePermissions(AuditPermissions.AuditLog.View)
        .WithSummary("Audit_GetAuditLogStatistics")
        .WithDisplayName("Get Audit Log Statistics API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<AuditLogStatisticsDto>>();
    }
}
