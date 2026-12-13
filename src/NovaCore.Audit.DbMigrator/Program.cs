using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

using NovaCore.BuildingBlock.Migration;

using NovaCore.Audit.DbMigrator.Hosting;
using NovaCore.Audit.Persistence.Engine;

var environmentName = Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT") ?? "Production";
var configuration = await ConfigurationEngine.BuildConfigurationAsync(environmentName);
var services = ConfigurationEngine.BuildServices(configuration);
services.AddMigration(
    new ConfigurationMigrationSettings(configuration),
    workflow => workflow.OnBefore = async (context, ct) =>
    {
        var mongo = context.Services.GetRequiredService<AuditMongoContext>();
        await AuditIndexes.CreateAsync(mongo, ct);
    },
    typeof(Program).Assembly);

await using var provider = services.BuildServiceProvider();
var logger = provider.GetRequiredService<ILogger<Program>>();
logger.LogInformation("Audit.DbMigrator starting (environment: {Environment})", environmentName);

if (!await provider.RunMigrationsAsync())
{
    logger.LogCritical("Audit.DbMigrator failed");
    return 1;
}

logger.LogInformation("Audit.DbMigrator completed");
return 0;
