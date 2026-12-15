using NovaCore.BuildingBlock.Infrastructure.Observability;
using NovaCore.BuildingBlock.Messaging.Kafka.Tracing;
using NovaCore.BuildingBlock.Observability.Logging;
using NovaCore.BuildingBlock.Observability.Logging.Configuration;
using NovaCore.BuildingBlock.Observability.Logging.Seq;
using NovaCore.BuildingBlock.Observability.Logging.Seq.Configuration;
using NovaCore.BuildingBlock.Observability.Tracing;
using NovaCore.BuildingBlock.Observability.Tracing.Configuration;
using NovaCore.BuildingBlock.Vault;
using NovaCore.BuildingBlock.Vault.Configuration;

using NovaCore.Audit.API;
using NovaCore.Audit.Application;
using NovaCore.Audit.Infrastructure;
using NovaCore.Audit.Persistence;

using Serilog;

var builder = WebApplication.CreateBuilder(args);

// Personal settings win over the shared files; environment variables and then Vault still win over them
builder.Configuration
    .AddJsonFile(
        "appsettings.secret.json",
        optional: true,
        reloadOnChange: false)
    .AddJsonFile(
        $"appsettings.{builder.Environment.EnvironmentName}.secret.json",
        optional: true,
        reloadOnChange: false)
    .AddEnvironmentVariables()
    .AddCommandLine(args);

var vault = builder.Configuration.GetSection("Vault").Get<VaultOptions>() ?? new();
await builder.Configuration.AddVaultSecretsAsync(vault);

builder.Host.UseSerilog((context, config) => config
    .ConfigureAppLogging("audit-api", context.Configuration.GetSection("Logging:App").Get<AppLoggingOptions>())
    .WriteToSeq(context.Configuration.GetSection("Logging:Seq").Get<SeqLoggingOptions>() ?? new() { Enabled = false }));

builder.Services
    .AddPersistence(builder.Configuration)
    .AddApplication()
    .AddInfrastructure(builder.Configuration)
    .AddPresentation(builder.Configuration)
    .AddOtlpTracing(
        "audit-api",
        builder.Configuration.GetSection("Tracing").Get<TracingOptions>() ?? new() { Enabled = false },
        tracing => tracing
        .AddKafkaMessagingTracing()
        .AddInfrastructureTracing());

var app = builder.Build();

// Indexes and permissions belong to the DbMigrator, which runs before this service starts
app.UseApplication();

app.Run();
