using MediatR;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

using MongoDB.Driver;

using NovaCore.Audit.Application.Features.Cleanups.Commands.RunDueCleanups;
using NovaCore.Audit.Infrastructure.Cleanups;
using NovaCore.BuildingBlock.BackgroundJobs.Jobs;

namespace NovaCore.Audit.UnitTests.Infrastructure;

public sealed class CleanupRegistrationTests
{
    [Fact]
    public async Task Job_RunsTheDueCleanups()
    {
        var sender = Substitute.For<ISender>();

        await new CleanupRecurringJob(sender).ExecuteAsync(
            CancellationToken.None);

        await sender
            .Received()
            .Send(new RunDueCleanupsCommand(), CancellationToken.None);
    }

    [Theory]
    [InlineData("true", true)]
    [InlineData("false", false)]
    public void Worker_IsRegisteredOnlyWhileEnabled(
        string enabled,
        bool registered)
    {
        var services = Register(("Cleanup:Enabled", enabled));

        services
            .Any(x => x.ServiceType == typeof(CleanupRecurringJob))
            .ShouldBe(registered);
    }

    [Theory]
    [InlineData("Cleanup:MinimumRetentionDays", "0")]
    [InlineData("Cleanup:BatchSize", "0")]
    [InlineData("Cleanup:MaxDeletesPerRun", "10")]
    public void ABadLimitStopsStartup(
        string key,
        string value)
    {
        Should.Throw<InvalidOperationException>(() => Register((key, value)));
    }

    /// <summary>
    /// Registers cleanup with one setting
    /// </summary>
    /// <param name="setting">Key and value</param>
    /// <returns>The services</returns>
    private static IServiceCollection Register(
        (string Key, string Value) setting)
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                [setting.Key] = setting.Value,
            })
            .Build();
        var database = new MongoClient("mongodb://localhost:27017").GetDatabase("audit_tests");

        return new ServiceCollection().AddCleanup(configuration, database);
    }
}
