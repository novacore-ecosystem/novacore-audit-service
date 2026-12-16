using NovaCore.BuildingBlock.Contract.Grpc.Users.V1;
using NovaCore.BuildingBlock.Grpc.Client;

using NovaCore.Audit.Application.Abstractions.Services;

namespace NovaCore.Audit.Infrastructure.Actors;

public static class ActorExtensions
{
    /// <summary>
    /// Registers the actor lookup, or a stand-in while it is off
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <param name="configuration">Configuration</param>
    /// <returns>The same collection</returns>
    internal static IServiceCollection AddActorDirectory(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var section = configuration.GetSection(ActorSettings.Section);
        var settings = section.Get<ActorSettings>() ?? new();
        if (!settings.Enabled)
        {
            services.AddScoped<IActorDirectory, NoActorDirectory>();
            return services;
        }

        if (!IsComplete(settings))
            throw new InvalidOperationException("Actors needs an http or https Address and a ServiceKey, or Actors:Enabled set to false.");

        services.Configure<ActorSettings>(section);
        services.AddGrpcClient<UserGrpcService.UserGrpcServiceClient>(
            new Uri(settings.Address));
        services.AddScoped<IActorDirectory, UserServiceActorDirectory>();

        return services;
    }

    /// <summary>
    /// Whether the enabled lookup can reach the user service
    /// </summary>
    /// <param name="settings">Settings</param>
    /// <returns>True when complete</returns>
    private static bool IsComplete(ActorSettings settings)
        => IsHttpUrl(settings.Address)
            && !string.IsNullOrWhiteSpace(settings.ServiceKey);

    /// <summary>
    /// Whether the text is an absolute web address
    /// </summary>
    /// <param name="address">Address</param>
    /// <returns>True for http and https</returns>
    private static bool IsHttpUrl(string address)
        => Uri.TryCreate(
            address,
            UriKind.Absolute,
            out var uri)
            && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps);
}
