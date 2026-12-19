using Grpc.Core;

using NovaCore.BuildingBlock.Application.Abstractions.Services;
using NovaCore.BuildingBlock.Contract.Grpc.Users.V1;
using NovaCore.BuildingBlock.SharedKernel.Constants;

using NovaCore.Audit.Application.Abstractions.Services;

namespace NovaCore.Audit.Infrastructure.Actors;

/// <summary>
/// Asks the user service for actor names; an unreachable service only costs the names
/// </summary>
public sealed class UserServiceActorDirectory(
    UserGrpcService.UserGrpcServiceClient client,
    IOptions<ActorSettings> settings,
    IAppLogger<UserServiceActorDirectory> logger) : IActorDirectory
{
    private static readonly TimeSpan _timeout = TimeSpan.FromSeconds(3);

    public async Task<IReadOnlyDictionary<string, string>> GetNamesAsync(
        IReadOnlyCollection<string> actorIds,
        CancellationToken ct = default)
    {
        Dictionary<string, string> names = [];
        var userIds = actorIds
            .Where(IsUserId)
            .ToArray();
        if (userIds.Length == 0) return names;

        var request = new GetUsersRequest();
        request.UserIds.AddRange(userIds);
        var headers = new Metadata { { HeaderKeyConstant.ServiceKey, settings.Value.ServiceKey } };

        try
        {
            var deadline = DateTime.UtcNow + _timeout;
            var response = await client.GetUsersAsync(
                request,
                headers,
                deadline,
                ct);

            var found = response.Items
                .Where(x => x.Found);
            foreach (var user in found)
                names[user.UserId] = user.DisplayName;
        }
        catch (RpcException error)
        {
            logger.Warning(
                "Actor names could not be looked up: {Status}",
                error.StatusCode);
        }

        return names;
    }

    /// <summary>
    /// Whether the actor can be a user; system actors have other ids
    /// </summary>
    /// <param name="actorId">Actor id</param>
    /// <returns>True for a guid</returns>
    private static bool IsUserId(
        string actorId) => Guid.TryParse(actorId, out _);
}
