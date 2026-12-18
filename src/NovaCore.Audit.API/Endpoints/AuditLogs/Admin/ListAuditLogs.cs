using NovaCore.Audit.Application.Features.AuditLogs.DTOs;
using NovaCore.Audit.Application.Features.AuditLogs.Queries.ListAuditLogs;
using NovaCore.BuildingBlock.Messaging.Audit;

namespace NovaCore.Audit.API.Endpoints.AuditLogs.Admin;

public sealed class ListAuditLogsEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# List Audit Logs API",
        "",
        "## User story",
        "As a user with the right permission, I can list audit logs.",
        "",
        "## Notes",
        "- Requires permission `audit:view`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/admin/audit-logs", async (
            [FromQuery] Guid? tenantId,
            [FromQuery] Guid? appId,
            [FromQuery] string? service,
            [FromQuery] string? rootType,
            [FromQuery] string? rootId,
            [FromQuery] AuditAction? action,
            [FromQuery] string? actor,
            [FromQuery] string? correlationId,
            [FromQuery] DateTime? from,
            [FromQuery] DateTime? to,
            [FromQuery] int? page,
            [FromQuery] int? pageSize,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var filter = new AuditLogFilter
            {
                TenantId = tenantId,
                AppId = appId,
                Service = service,
                RootEntityType = rootType,
                RootEntityId = rootId,
                Action = action,
                Actor = actor,
                CorrelationId = correlationId,
                From = from,
                To = to,
            };
            var query = new ListAuditLogsQuery(
                filter,
                page ?? 1,
                pageSize ?? 20);
            var response = await sender.Send(query, ct);
            return ApiResponse<PaginatedResult<AuditLogListItemDto>>.Ok(response);
        })
        .WithTags("AuditLogs (Admin)")
        .RequirePermissions(AuditPermissions.AuditLog.View)
        .WithSummary("Audit_ListAuditLogs")
        .WithDisplayName("List Audit Logs API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<PaginatedResult<AuditLogListItemDto>>>();
    }
}
