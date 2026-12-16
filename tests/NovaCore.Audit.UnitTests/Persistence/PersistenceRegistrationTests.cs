using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

using NovaCore.Audit.Application.Abstractions.Persistence.AuditLogs;
using NovaCore.Audit.Application.Abstractions.Persistence.Cleanups;
using NovaCore.Audit.Persistence;

namespace NovaCore.Audit.UnitTests.Persistence;

public sealed class PersistenceRegistrationTests
{
    [Fact]
    public async Task EveryStoreResolves()
    {
        var settings = new Dictionary<string, string?>
        {
            ["ConnectionStrings:MongoDB"] = "mongodb://localhost:27017",
        };
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(settings)
            .Build();
        var services = new ServiceCollection()
            .AddPersistence(configuration);

        await using var provider = services.BuildServiceProvider();
        await using var scope = provider.CreateAsyncScope();

        Type[] stores =
        [
            typeof(IAuditLogReadService),
            typeof(IAuditLogWriteService),
            typeof(IAuditLogPurgeService),
            typeof(ICleanupJobReadService),
            typeof(ICleanupJobWriteService),
            typeof(ICleanupRunReadService),
            typeof(ICleanupRunWriteService),
        ];
        foreach (var store in stores)
            scope.ServiceProvider.GetRequiredService(store).ShouldNotBeNull();
    }

    [Fact]
    public void AMissingConnectionStringStopsStartup()
    {
        var configuration = new ConfigurationBuilder().Build();

        var error = Should.Throw<InvalidOperationException>(() => new ServiceCollection().AddPersistence(configuration));

        error.Message.ShouldContain("ConnectionStrings:MongoDB");
    }
}
