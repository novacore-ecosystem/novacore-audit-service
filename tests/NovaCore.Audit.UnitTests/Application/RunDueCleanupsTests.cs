using NovaCore.Audit.Application.Abstractions.Persistence.AuditLogs;
using NovaCore.Audit.Application.Abstractions.Persistence.Cleanups;
using NovaCore.Audit.Application.Features.Cleanups.Commands.RunDueCleanups;
using NovaCore.Audit.Application.Features.Cleanups.Common;
using NovaCore.Audit.Domain.Cleanups;
using NovaCore.Audit.Domain.Cleanups.Enums;

namespace NovaCore.Audit.UnitTests.Application;

public sealed class RunDueCleanupsTests
{
    private readonly ICleanupJobReadService _jobReadService = Substitute.For<ICleanupJobReadService>();
    private readonly ICleanupJobWriteService _jobWriteService = Substitute.For<ICleanupJobWriteService>();
    private readonly ICleanupRunWriteService _runWriteService = Substitute.For<ICleanupRunWriteService>();
    private readonly IAuditLogPurgeService _purgeService = Substitute.For<IAuditLogPurgeService>();
    private readonly CleanupSettings _settings = new()
    {
        BatchSize = 10,
        MaxDeletesPerRun = 20,
    };

    [Fact]
    public async Task Handle_DeletesInBatchesAndSchedulesTheNextRun()
    {
        var job = GivenDueJob(retentionDays: 90);
        GivenBatches(10, 4);

        var run = await HandleAsync();

        run!.Status.ShouldBe(CleanupRunStatus.Succeeded);
        run.Trigger.ShouldBe(CleanupTrigger.Manual);
        run.DeletedCount.ShouldBe(14);
        run.Cutoff.ShouldBe(CleanupFixture.Now.UtcDateTime.AddDays(-90));
        await _jobWriteService.Received().CompleteRunAsync(
            job.Id,
            CleanupFixture.Now.UtcDateTime,
            new DateTime(
                2026,
                2,
                1,
                3,
                0,
                0,
                DateTimeKind.Utc),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_StopsAtTheLimitAndStaysDue()
    {
        GivenDueJob(retentionDays: 90);
        GivenBatches(10, 10, 10);

        var run = await HandleAsync();

        run!.DeletedCount.ShouldBe(20);
        await _jobWriteService
            .DidNotReceiveWithAnyArgs()
            .CompleteRunAsync(default, default, default);
    }

    [Fact]
    public async Task Handle_RecordsAFailedRunAndWaitsForTheSchedule()
    {
        var job = GivenDueJob(retentionDays: 90);
        _purgeService
            .DeleteBatchAsync(
                Arg.Any<AuditPurgeCriteria>(),
                Arg.Any<int>(),
                Arg.Any<CancellationToken>())
            .Returns<int>(_ => throw new InvalidOperationException("store is down"));

        var run = await HandleAsync();

        run!.Status.ShouldBe(CleanupRunStatus.Failed);
        run.Error.ShouldBe("store is down");
        await _jobWriteService
            .Received()
            .CompleteRunAsync(
                job.Id,
                Arg.Any<DateTime>(),
                Arg.Any<DateTime?>(),
                Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_NeverGoesBelowTheMinimumRetention()
    {
        GivenDueJob(retentionDays: 1);
        GivenBatches(0);

        var run = await HandleAsync();

        run!.Cutoff.ShouldBe(CleanupFixture.Now.UtcDateTime.AddDays(-30));
    }

    [Fact]
    public async Task Handle_LeavesJobsThatAreNotDue()
    {
        _jobReadService
            .ListAsync(Arg.Any<CancellationToken>())
            .Returns([new AuditCleanupJob
            {
                Name = "old",
                Enabled = false,
            }]);

        var run = await HandleAsync();

        run.ShouldBeNull();
        await _runWriteService
            .Received()
            .FailInterruptedAsync(
                CleanupFixture.Now.UtcDateTime,
                Arg.Any<CancellationToken>());
    }

    /// <summary>
    /// Makes one requested job available
    /// </summary>
    /// <param name="retentionDays">Retention of the job</param>
    /// <returns>The job</returns>
    private AuditCleanupJob GivenDueJob(int retentionDays)
    {
        var job = CleanupFixture.GivenJob(_jobReadService, "0 3 * * *");
        job.RetentionDays = retentionDays;
        job.RunRequestedBy = "a";
        _jobReadService
            .ListAsync(Arg.Any<CancellationToken>())
            .Returns([job]);

        return job;
    }

    /// <summary>
    /// Sets how much each delete call removes
    /// </summary>
    /// <param name="first">First batch</param>
    /// <param name="rest">Later batches</param>
    private void GivenBatches(
        int first,
        params int[] rest)
    {
        _purgeService
            .DeleteBatchAsync(
                Arg.Any<AuditPurgeCriteria>(),
                Arg.Any<int>(),
                Arg.Any<CancellationToken>())
            .Returns(first, rest);
    }

    /// <summary>
    /// Runs the command
    /// </summary>
    /// <returns>The recorded run, or null when none started</returns>
    private async Task<AuditCleanupRun?> HandleAsync()
    {
        AuditCleanupRun? run = null;
        await _runWriteService.AddAsync(
            Arg.Do<AuditCleanupRun>(x => run = x),
            Arg.Any<CancellationToken>());
        var handler = new RunDueCleanupsHandler(
            _jobReadService,
            _jobWriteService,
            _runWriteService,
            _purgeService,
            _settings,
            CleanupFixture.Clock());

        await handler.Handle(new RunDueCleanupsCommand());

        return run;
    }
}
