using NovaCore.Audit.Application.Features.AuditLogs.DTOs;
using NovaCore.Audit.Application.Features.AuditLogs.Queries.GetAuditLogStatistics;

namespace NovaCore.Audit.API.Endpoints.AuditLogs;

public sealed class GetAuditLogStatisticsEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/audit-logs/statistics", async (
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
        .WithTags("AuditLogs")
        .RequirePermissions(AuditPermissions.AuditLog.View)
        .WithSummary("Audit_GetAuditLogStatistics")
        .WithDisplayName("Get Audit Log Statistics API")
        .Produces<ApiResponse<AuditLogStatisticsDto>>();
    }
}
