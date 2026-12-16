using NovaCore.Audit.Application.Features.AuditLogs.DTOs;
using NovaCore.Audit.Application.Features.AuditLogs.Queries.GetAuditLog;

namespace NovaCore.Audit.API.Endpoints.AuditLogs.Admin;

public sealed class GetAuditLogEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app
            .MapGet(
                "/admin/audit-logs/{id:guid}",
                async (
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
            .Produces<ApiResponse<AuditLogDto>>();
    }
}
