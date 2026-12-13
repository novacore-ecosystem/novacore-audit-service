namespace NovaCore.Audit.Application.Abstractions.Services;

public interface IActorDirectory
{
    /// <summary>
    /// Looks up display names; a failed lookup gives no names instead of an error.
    /// </summary>
    /// <param name="actorIds">A collection of actor ids</param>
    /// <returns>Names of the actors that were found, by actor id</returns>
    Task<IReadOnlyDictionary<string, string>> GetNamesAsync(
        IReadOnlyCollection<string> actorIds,
        CancellationToken ct = default);
}
