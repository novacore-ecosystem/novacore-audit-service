using NovaCore.Audit.Application.Abstractions.Persistence.Cleanups;
using NovaCore.Audit.Application.Abstractions.Tenancy;
using NovaCore.Audit.Application.Common;
using NovaCore.Audit.Application.Features.Cleanups.Common;
using NovaCore.Audit.Domain.Cleanups;
using NovaCore.BuildingBlock.Application.Abstractions.Services;

namespace NovaCore.Audit.Application.Features.Cleanups.Commands.RunCleanupJob;

public sealed class RunCleanupJobHandler(
    ICleanupJobReadService readService,
    ICleanupJobWriteService writeService,
    ICurrentUserService currentUser,
    ITenantContext tenantContext,
    CleanupSettings settings) : ICommandHandler<RunCleanupJobCommand>
{
    public async Task Handle(
        RunCleanupJobCommand request,
        CancellationToken ct = default)
    {
        tenantContext.EnsurePlatformOperator();
        if (!settings.Enabled)
            throw new ConflictException("Cleanup is turned off in the settings, so the run would never start.");

        var job = await readService.FindAsync(request.Id, ct)
            ?? throw new NotFoundException(nameof(AuditCleanupJob), request.Id);

        var operatorId = currentUser.GetUserId()?.ToString() ?? "unknown";

        await writeService.RequestRunAsync(
            job.Id,
            operatorId,
            ct);
    }
}
