using Cronos;

namespace NovaCore.Audit.Application.Features.Cleanups.Common;

public static class CleanupSchedule
{
    /// <summary>
    /// Whether the text is a cron expression of five fields.
    /// </summary>
    /// <param name="expression">Cron expression</param>
    /// <returns>True when it parses</returns>
    public static bool IsValid(string expression)
        => CronExpression.TryParse(expression, out _);

    /// <summary>
    /// Finds the next time a job is scheduled for.
    /// </summary>
    /// <param name="expression">Cron expression in UTC</param>
    /// <param name="enabled">Whether the schedule is active</param>
    /// <param name="now">Current time in UTC</param>
    /// <returns>The next run, or null when nothing is scheduled</returns>
    public static DateTime? NextRun(
        string? expression,
        bool enabled,
        DateTime now)
        => enabled && expression is not null
            ? CronExpression.Parse(expression).GetNextOccurrence(now)
            : null;
}
