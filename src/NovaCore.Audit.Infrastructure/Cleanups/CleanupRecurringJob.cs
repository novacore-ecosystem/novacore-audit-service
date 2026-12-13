using NovaCore.BuildingBlock.BackgroundJobs.Jobs;

using NovaCore.Audit.Application.Features.Cleanups.Commands.RunDueCleanups;

namespace NovaCore.Audit.Infrastructure.Cleanups;

/// <summary>
/// Looks every minute for cleanup jobs that are due; the lease keeps one instance at a time on it.
/// </summary>
public sealed class CleanupRecurringJob(ISender sender) : IRecurringJob
{
    public string JobId => "audit-cleanup";

    public string CronExpression => "* * * * *";

    public bool IsInit => false;

    public async Task ExecuteAsync(CancellationToken cancellationToken)
    {
        var command = new RunDueCleanupsCommand();
        await sender.Send(command, cancellationToken);
    }
}
