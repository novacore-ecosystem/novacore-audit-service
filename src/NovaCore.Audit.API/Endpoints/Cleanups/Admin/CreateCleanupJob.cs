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
        "As a platform operator, I define a rule that deletes audit entries older than a retention period.",
        "",
        "## Notes",
        "- Requires permission `audit-service:cleanup-jobs:create`.",
        "- Platform operators only.",
        "- `name` is required (max 200). `retentionDays` cannot be lower than the configured minimum (30 by default).",
        "- `schedule` is optional: a five-field cron expression in UTC. Without it the job only runs on demand.",
        "- `service`, `tenantId` and `rootEntityType` narrow the entries the rule deletes; leave them empty to cover everything.",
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
        .RequirePermissions(AuditPermissions.CleanupJob.Create)
        .WithSummary("Audit_CreateCleanupJob")
        .WithDisplayName("Create Cleanup Job API")
        .WithDescription(API_DESC.JoinToString("\n"))
        .Produces<ApiResponse<Guid>>();
    }
}
