using NovaCore.Audit.Application.Abstractions.Persistence.Cleanups;
using NovaCore.Audit.Application.Abstractions.Tenancy;
using NovaCore.Audit.Application.Common;
using NovaCore.Audit.Application.Features.Cleanups.Common;
using NovaCore.Audit.Domain.Cleanups;
using NovaCore.BuildingBlock.Application.Abstractions.Services;

namespace NovaCore.Audit.Application.Features.Cleanups.Commands.CreateCleanupJob;

public sealed class CreateCleanupJobHandler(
    ICleanupJobWriteService writeService,
    ICurrentUserService currentUser,
    ITenantContext tenantContext,
    TimeProvider timeProvider) : ICommandHandler<CreateCleanupJobCommand, Guid>
{
    public async Task<Guid> Handle(
        CreateCleanupJobCommand request,
        CancellationToken ct = default)
    {
        tenantContext.EnsurePlatformOperator();

        var rule = request.Rule;
        var schedule = CleanupText.Optional(rule.Schedule);
        var now = timeProvider.GetUtcNow().UtcDateTime;
        var operatorId = currentUser.GetUserId()?.ToString();

        var job = new AuditCleanupJob
        {
            Id = Guid.CreateVersion7(),
            Name = rule.Name.Trim(),
            RetentionDays = rule.RetentionDays,
            Service = CleanupText.Optional(rule.Service),
            TenantId = rule.TenantId,
            RootEntityType = CleanupText.Optional(rule.RootEntityType),
            Schedule = schedule,
            Enabled = request.Enabled,
            NextRunAt = CleanupSchedule.NextRun(
                schedule,
                request.Enabled,
                now),
            CreatedBy = operatorId,
            UpdatedBy = operatorId,
        };

        await writeService.AddAsync(job, ct);

        return job.Id;
    }
}
