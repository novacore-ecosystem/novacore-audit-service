using NovaCore.Audit.Application.Abstractions.Persistence.AuditLogs;
using NovaCore.Audit.Application.Abstractions.Persistence.Cleanups;
using NovaCore.Audit.Application.Features.Cleanups.Common;
using NovaCore.Audit.Domain.Cleanups;
using NovaCore.Audit.Domain.Cleanups.Enums;

namespace NovaCore.Audit.Application.Features.Cleanups.Commands.RunDueCleanups;

/// <summary>
/// Runs every job that is due; only one instance of the service may do this at a time
/// </summary>
public sealed class RunDueCleanupsHandler(
    ICleanupJobReadService jobReadService,
    ICleanupJobWriteService jobWriteService,
    ICleanupRunWriteService runWriteService,
    IAuditLogPurgeService purgeService,
    CleanupSettings settings,
    TimeProvider timeProvider) : ICommandHandler<RunDueCleanupsCommand>
{
    public async Task Handle(
        RunDueCleanupsCommand request,
        CancellationToken ct = default)
    {
        // Nothing else is running now, so a run still marked as running died with its process
        await runWriteService.FailInterruptedAsync(Now(), ct);

        var jobs = await jobReadService.ListAsync(ct);
        var dueJobs = jobs
            .Where(x => x.IsDue(Now()))
            .ToArray();
        foreach (var job in dueJobs)
            await RunAsync(job, ct);
    }

    /// <summary>
    /// Deletes what one job matches and records the run
    /// </summary>
    /// <param name="job">Cleanup job</param>
    private async Task RunAsync(
        AuditCleanupJob job,
        CancellationToken ct)
    {
        // The setting may have been raised after the job was saved
        var retentionDays = Math.Max(
            job.RetentionDays,
            settings.MinimumRetentionDays);
        var criteria = new AuditPurgeCriteria(
            Now().AddDays(-retentionDays),
            job.Service,
            job.TenantId,
            job.RootEntityType);
        var run = new AuditCleanupRun
        {
            Id = Guid.CreateVersion7(),
            JobId = job.Id,
            JobName = job.Name,
            Trigger = job.RunRequestedBy is null
                ? CleanupTrigger.Schedule
                : CleanupTrigger.Manual,
            RequestedBy = job.RunRequestedBy,
            Cutoff = criteria.Before,
            Status = CleanupRunStatus.Running,
        };
        await runWriteService.AddAsync(run, ct);

        var drained = await DeleteAsync(run, criteria, ct);

        run.FinishedAt = Now();
        await runWriteService.FinishAsync(run, ct);

        // A capped run stays due, so the next one carries on
        if (drained)
            await ScheduleNextAsync(job.Id, ct);
    }

    /// <summary>
    /// Deletes in batches until nothing matches or the run reaches its limit
    /// </summary>
    /// <param name="run">Run that collects the result</param>
    /// <param name="criteria">What to delete</param>
    /// <returns>False when entries are left for another run</returns>
    private async Task<bool> DeleteAsync(
        AuditCleanupRun run,
        AuditPurgeCriteria criteria,
        CancellationToken ct)
    {
        try
        {
            int deleted;
            do
            {
                deleted = await purgeService.DeleteBatchAsync(
                    criteria,
                    settings.BatchSize,
                    ct);
                run.DeletedCount += deleted;
            }
            while (deleted == settings.BatchSize && run.DeletedCount < settings.MaxDeletesPerRun);

            run.Status = CleanupRunStatus.Succeeded;

            return deleted < settings.BatchSize;
        }
        catch (Exception error) when (error is not OperationCanceledException)
        {
            run.Status = CleanupRunStatus.Failed;
            run.Error = error.Message;

            // Waits for the next schedule instead of failing every minute
            return true;
        }
    }

    /// <summary>
    /// Records the run on the job, which may have been edited or deleted meanwhile
    /// </summary>
    /// <param name="jobId">Job id</param>
    private async Task ScheduleNextAsync(
        Guid jobId,
        CancellationToken ct)
    {
        var job = await jobReadService.FindAsync(jobId, ct);
        if (job is null) return;

        var now = Now();
        var nextRunAt = CleanupSchedule.NextRun(
            job.Schedule,
            job.Enabled,
            now);

        await jobWriteService.CompleteRunAsync(
            job.Id,
            now,
            nextRunAt,
            ct);
    }

    /// <summary>
    /// Reads the current time
    /// </summary>
    /// <returns>The time in UTC</returns>
    private DateTime Now() => timeProvider.GetUtcNow().UtcDateTime;
}
