using NovaCore.Audit.Application.Features.Cleanups.Commands.CreateCleanupJob;
using NovaCore.Audit.Application.Features.Cleanups.DTOs;

namespace NovaCore.Audit.API.Endpoints.Cleanups.Admin;

public sealed record CreateCleanupJobRequest(
    string Name,
    int RetentionDays,
    string? Service,
    Guid? TenantId,
    string? RootEntityType,
    string? Schedule,
    bool Enabled);

public sealed class CreateCleanupJobEndpoint : ICarterModule
{
    private readonly string[] API_DESC = [
        "# Create Cleanup Job API",
        "",
        "## User story",
        "As a user with the right permission, I can create cleanup job.",
        "",
        "## Notes",
        "- Requires permission `audit:manage`.",
    ];

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/admin/cleanup-jobs", async (
            [FromBody] CreateCleanupJobRequest request,
            [FromServices] ISender sender,
            CancellationToken ct = default) =>
        {
            var rule = new CleanupJobRule
            {
                Name = request.Name,
                RetentionDays = request.RetentionDays,
                Service = request.Service,
                TenantId = request.TenantId,
                RootEntityType = request.RootEntityType,
                Schedule = request.Schedule,
            };
            var command = new CreateCleanupJobCommand(
                rule,
                request.Enabled);
            var id = await sender.Send(command, ct);
            return ApiResponse<Guid>.Ok(id);
        })
        .WithTags("Cleanups (Admin)")
        .RequirePermissions(AuditPermissions.AuditLog.Manage)
        .WithSummary("Audit_CreateCleanupJob")
        .WithDisplayName("Create Cleanup Job API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<Guid>>();
    }
}
