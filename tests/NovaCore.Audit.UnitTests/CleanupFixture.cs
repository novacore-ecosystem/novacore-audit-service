using NovaCore.Audit.Application.Abstractions.Persistence.Cleanups;
using NovaCore.Audit.Domain.Cleanups;

namespace NovaCore.Audit.UnitTests;

public static class CleanupFixture
{
    /// <summary>Time every cleanup test runs at</summary>
    public static readonly DateTimeOffset Now = new(
        2026,
        1,
        31,
        12,
        0,
        0,
        TimeSpan.Zero);

    /// <summary>
    /// Builds a clock standing at the test time
    /// </summary>
    /// <returns>The clock</returns>
    public static TimeProvider Clock()
    {
        var clock = Substitute.For<TimeProvider>();
        clock.GetUtcNow().Returns(Now);

        return clock;
    }

    /// <summary>
    /// Builds a job and makes the store return it
    /// </summary>
    /// <param name="readService">Job store</param>
    /// <param name="schedule">Cron expression</param>
    /// <returns>The job</returns>
    public static AuditCleanupJob GivenJob(
        ICleanupJobReadService readService,
        string? schedule = null)
    {
        var job = new AuditCleanupJob
        {
            Id = Guid.NewGuid(),
            Name = "old",
            RetentionDays = 90,
            Schedule = schedule,
            Enabled = true,
        };
        readService
            .FindAsync(job.Id, Arg.Any<CancellationToken>())
            .Returns(job);

        return job;
    }
}
