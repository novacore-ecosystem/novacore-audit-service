using NovaCore.Audit.Application.Features.AuditLogs.DTOs;
using NovaCore.Audit.Application.Features.AuditLogs.Queries.GetAuditStorage;

namespace NovaCore.Audit.API.Endpoints.AuditLogs.Admin;

public sealed class GetAuditStorageEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Get Audit Storage API",
        "",
        "## User story",
        "As a user with the right permission, I can get audit storage.",
        "",
        "## Notes",
        "- Requires permission `audit:view`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/admin/audit-logs/storage", async (
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var query = new GetAuditStorageQuery();
            var response = await sender.Send(query, ct);
            return ApiResponse<AuditStorageDto>.Ok(response);
        })
        .WithTags("AuditLogs (Admin)")
        .RequirePermissions(AuditPermissions.AuditLog.View)
        .WithSummary("Audit_GetAuditStorage")
        .WithDisplayName("Get Audit Storage API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<AuditStorageDto>>();
    }
}
