using NovaCore.Audit.Application.Abstractions.Persistence.Cleanups;
using NovaCore.Audit.Application.Abstractions.Tenancy;
using NovaCore.Audit.Application.Common;
using NovaCore.Audit.Domain.Cleanups;

namespace NovaCore.Audit.Application.Features.Cleanups.Commands.DeleteCleanupJob;

public sealed class DeleteCleanupJobHandler(
    ICleanupJobReadService readService,
    ICleanupJobWriteService writeService,
    ITenantContext tenantContext) : ICommandHandler<DeleteCleanupJobCommand>
{
    public async Task Handle(
        DeleteCleanupJobCommand request,
        CancellationToken ct = default)
    {
        tenantContext.EnsurePlatformOperator();

        var job = await readService.FindAsync(request.Id, ct)
            ?? throw new NotFoundException(nameof(AuditCleanupJob), request.Id);

        await writeService.DeleteAsync(job.Id, ct);
    }
}
