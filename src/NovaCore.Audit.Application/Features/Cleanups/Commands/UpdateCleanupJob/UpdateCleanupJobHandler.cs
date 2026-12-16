using NovaCore.Audit.Application.Abstractions.Persistence.Cleanups;
using NovaCore.Audit.Application.Abstractions.Tenancy;
using NovaCore.Audit.Application.Common;
using NovaCore.Audit.Application.Features.Cleanups.Common;
using NovaCore.Audit.Domain.Cleanups;
using NovaCore.BuildingBlock.Application.Abstractions.Services;

namespace NovaCore.Audit.Application.Features.Cleanups.Commands.UpdateCleanupJob;

public sealed class UpdateCleanupJobHandler(
    ICleanupJobReadService readService,
    ICleanupJobWriteService writeService,
    ICurrentUserService currentUser,
    ITenantContext tenantContext,
    TimeProvider timeProvider) : ICommandHandler<UpdateCleanupJobCommand>
{
    public async Task Handle(
        UpdateCleanupJobCommand request,
        CancellationToken ct = default)
    {
        tenantContext.EnsurePlatformOperator();

        var job = await readService.FindAsync(request.Id, ct)
            ?? throw new NotFoundException(nameof(AuditCleanupJob), request.Id);

        var rule = request.Rule;
        var schedule = CleanupText.Optional(rule.Schedule);
        var now = timeProvider.GetUtcNow().UtcDateTime;

        job.Name = rule.Name.Trim();
        job.RetentionDays = rule.RetentionDays;
        job.Service = CleanupText.Optional(rule.Service);
        job.TenantId = rule.TenantId;
        job.RootEntityType = CleanupText.Optional(rule.RootEntityType);
        job.Schedule = schedule;
        job.NextRunAt = CleanupSchedule.NextRun(
            schedule,
            job.Enabled,
            now);
        job.UpdatedBy = currentUser.GetUserId()?.ToString();

        await writeService.UpdateRuleAsync(job, ct);
    }
}
