using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

using NovaCore.Audit.DbMigrator.Hosting;
using NovaCore.Audit.Persistence.Engine;
using NovaCore.BuildingBlock.Messaging.Outbox.Publishing;

namespace NovaCore.Audit.UnitTests.DbMigrator;

public sealed class ConfigurationEngineTests
{
    [Fact]
    public async Task BuildServices_CanIndexAndPublish()
    {
        var settings = new Dictionary<string, string?>
        {
            ["ConnectionStrings:MongoDB"] = "mongodb://localhost:27017",
            ["Kafka:BootstrapServers"] = "localhost:9092",
        };
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(settings)
            .Build();

        await using var provider = ConfigurationEngine.BuildServices(configuration)
            .BuildServiceProvider();
        await using var scope = provider.CreateAsyncScope();

        scope.ServiceProvider
            .GetRequiredService<AuditMongoContext>()
            .ShouldNotBeNull();
        scope.ServiceProvider
            .GetRequiredService<IEventOutbox>()
            .ShouldNotBeNull();
    }
}
