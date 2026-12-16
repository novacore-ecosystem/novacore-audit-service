using Grpc.Core;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

using NovaCore.Audit.Infrastructure.Actors;
using NovaCore.BuildingBlock.Application.Abstractions.Services;
using NovaCore.BuildingBlock.Contract.Grpc.Users.V1;

namespace NovaCore.Audit.UnitTests.Infrastructure;

public sealed class ActorDirectoryTests
{
    private readonly UserGrpcService.UserGrpcServiceClient _client = Substitute.For<UserGrpcService.UserGrpcServiceClient>();

    [Fact]
    public async Task GetNames_AsksOnlyForUsers()
    {
        var userId = Guid.NewGuid().ToString();
        var response = new GetUsersResponse();
        response.Items.Add(new UserProfileItem
        {
            Found = true,
            UserId = userId,
            DisplayName = "Ann",
        });
        GetUsersRequest? sent = null;
        _client
            .GetUsersAsync(
                Arg.Do<GetUsersRequest>(x => sent = x),
                Arg.Any<Metadata>(),
                Arg.Any<DateTime?>(),
                Arg.Any<CancellationToken>())
            .Returns(Call(Task.FromResult(response)));

        var names = await Directory().GetNamesAsync([userId, "system"]);

        sent!.UserIds.ShouldBe([userId]);
        names[userId].ShouldBe("Ann");
    }

    [Fact]
    public async Task GetNames_GivesNoNamesWhenTheServiceFails()
    {
        var failed = Task.FromException<GetUsersResponse>(
            new RpcException(new Status(StatusCode.Unavailable, "down")));
        _client
            .GetUsersAsync(
                Arg.Any<GetUsersRequest>(),
                Arg.Any<Metadata>(),
                Arg.Any<DateTime?>(),
                Arg.Any<CancellationToken>())
            .Returns(Call(failed));

        var names = await Directory()
            .GetNamesAsync([Guid.NewGuid().ToString()]);

        names.ShouldBeEmpty();
    }

    [Theory]
    [InlineData("", "key")]
    [InlineData("localhost:5001", "key")]
    [InlineData("http://localhost:5001", "")]
    public void AnEnabledLookupWithABadSettingStopsStartup(
        string address,
        string key)
    {
        var settings = new Dictionary<string, string?>
        {
            ["Actors:Enabled"] = "true",
            ["Actors:Address"] = address,
            ["Actors:ServiceKey"] = key,
        };
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(settings)
            .Build();

        Should.Throw<InvalidOperationException>(() => new ServiceCollection().AddActorDirectory(configuration));
    }

    /// <summary>
    /// Builds the directory around the substituted client
    /// </summary>
    /// <returns>The directory</returns>
    private UserServiceActorDirectory Directory()
        => new(
            _client,
            Options.Create(new ActorSettings
            {
                ServiceKey = "key",
            }),
            Substitute.For<IAppLogger<UserServiceActorDirectory>>());

    /// <summary>
    /// Wraps a response as a gRPC call
    /// </summary>
    /// <param name="response">Response task</param>
    /// <returns>The call</returns>
    private static AsyncUnaryCall<GetUsersResponse> Call(
        Task<GetUsersResponse> response)
        => new(
            response,
            Task.FromResult(new Metadata()),
            () => Status.DefaultSuccess,
            () => [],
            () => { });
}
