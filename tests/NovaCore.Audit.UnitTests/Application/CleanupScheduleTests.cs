using NovaCore.Audit.Application.Features.Cleanups.Common;

namespace NovaCore.Audit.UnitTests.Application;

public sealed class CleanupScheduleTests
{
    private static readonly DateTime _now = new(
        2026,
        1,
        31,
        12,
        0,
        0,
        DateTimeKind.Utc);

    [Theory]
    [InlineData("0 3 * * *", true)]
    [InlineData("every night", false)]
    public void IsValid_ReadsFiveFieldCron(
        string expression,
        bool expected)
    {
        CleanupSchedule.IsValid(expression).ShouldBe(expected);
    }

    [Fact]
    public void NextRun_IsTheNextMatchingTime()
    {
        var next = CleanupSchedule.NextRun(
            "0 3 * * *",
            true,
            _now);

        next.ShouldBe(new DateTime(
            2026,
            2,
            1,
            3,
            0,
            0,
            DateTimeKind.Utc));
    }

    [Theory]
    [InlineData("0 3 * * *", false)]
    [InlineData(null, true)]
    public void NextRun_IsEmptyWithoutAnActiveSchedule(
        string? expression,
        bool enabled)
    {
        CleanupSchedule.NextRun(
            expression,
            enabled,
            _now).ShouldBeNull();
    }
}
