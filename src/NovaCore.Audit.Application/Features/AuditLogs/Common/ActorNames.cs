namespace NovaCore.Audit.Application.Features.AuditLogs.Common;

public static class ActorNames
{
    /// <summary>
    /// Picks the distinct actors worth looking up
    /// </summary>
    /// <param name="actors">Actors of the entries</param>
    /// <returns>A collection of actor ids</returns>
    public static IReadOnlyCollection<string> DistinctOf(
        IEnumerable<string?> actors)
        => [.. actors.OfType<string>().Distinct()];

    /// <summary>
    /// Finds the name of an actor
    /// </summary>
    /// <param name="names">Names by actor id</param>
    /// <param name="actor">Actor id</param>
    /// <returns>The name, or null when unknown</returns>
    public static string? Find(
        IReadOnlyDictionary<string, string> names,
        string? actor)
        => actor is null
            ? null
            : names.GetValueOrDefault(actor);
}
