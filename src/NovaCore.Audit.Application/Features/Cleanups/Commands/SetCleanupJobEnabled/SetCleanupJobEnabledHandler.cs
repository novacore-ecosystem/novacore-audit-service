using NovaCore.Audit.Application.Abstractions.Persistence.Cleanups;
using NovaCore.Audit.Application.Abstractions.Tenancy;
using NovaCore.Audit.Application.Common;
using NovaCore.Audit.Application.Features.Cleanups.Common;
using NovaCore.Audit.Domain.Cleanups;
using NovaCore.BuildingBlock.Application.Abstractions.Services;

namespace NovaCore.Audit.Application.Features.Cleanups.Commands.SetCleanupJobEnabled;

public sealed class SetCleanupJobEnabledHandler(
    ICleanupJobReadService readService,
    ICleanupJobWriteService writeService,
    ICurrentUserService currentUser,
    ITenantContext tenantContext,
    TimeProvider timeProvider) : ICommandHandler<SetCleanupJobEnabledCommand>
{
    public async Task Handle(
        SetCleanupJobEnabledCommand request,
        CancellationToken ct = default)
    {
        tenantContext.EnsurePlatformOperator();

        var job = await readService.FindAsync(request.Id, ct)
            ?? throw new NotFoundException(nameof(AuditCleanupJob), request.Id);

        var now = timeProvider.GetUtcNow().UtcDateTime;
        var nextRunAt = CleanupSchedule.NextRun(
            job.Schedule,
            request.Enabled,
            now);
        var operatorId = currentUser.GetUserId()?.ToString();

        await writeService.SetEnabledAsync(
            job.Id,
            request.Enabled,
            nextRunAt,
            operatorId,
            ct);
    }
}
