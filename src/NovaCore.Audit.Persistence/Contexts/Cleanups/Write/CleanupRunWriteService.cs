using NovaCore.Audit.Application.Abstractions.Persistence.Cleanups;
using NovaCore.Audit.Domain.Cleanups.Enums;

namespace NovaCore.Audit.Persistence.Contexts.Cleanups.Write;

public sealed class CleanupRunWriteService(
    AuditMongoContext context) : ICleanupRunWriteService
{
    public async Task AddAsync(
        AuditCleanupRun run,
        CancellationToken ct = default)
    {
        await context.CleanupRuns.InsertOneAsync(run, cancellationToken: ct);
    }

    public async Task FinishAsync(
        AuditCleanupRun run,
        CancellationToken ct = default)
    {
        run.Touch();
        await context.CleanupRuns.ReplaceOneAsync(
            x => x.Id == run.Id,
            run,
            cancellationToken: ct);
    }

    public async Task FailInterruptedAsync(
        DateTime now,
        CancellationToken ct = default)
    {
        var update = Builders<AuditCleanupRun>.Update
            .Set(x => x.Status, CleanupRunStatus.Failed)
            .Set(x => x.Error, "The service stopped before the run finished.")
            .Set(x => x.FinishedAt, now)
            .Touch(now);

        await context.CleanupRuns.UpdateManyAsync(
            x => x.Status == CleanupRunStatus.Running,
            update,
            cancellationToken: ct);
    }
}
