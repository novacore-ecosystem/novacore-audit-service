using NovaCore.Audit.Application.Abstractions.Services;

namespace NovaCore.Audit.Infrastructure.Actors;

/// <summary>
/// Stands in while the lookup is turned off
/// </summary>
public sealed class NoActorDirectory : IActorDirectory
{
    public Task<IReadOnlyDictionary<string, string>> GetNamesAsync(
        IReadOnlyCollection<string> actorIds,
        CancellationToken ct = default)
        => Task.FromResult<IReadOnlyDictionary<string, string>>(
            new Dictionary<string, string>());
}
