using MongoDB.Driver;

using NovaCore.BuildingBlock.Messaging.Abstractions;
using NovaCore.BuildingBlock.Messaging.Inbox;
using NovaCore.BuildingBlock.Messaging.Inbox.Configuration;
using NovaCore.BuildingBlock.Messaging.Kafka;
using NovaCore.BuildingBlock.Messaging.Kafka.Configuration;
using NovaCore.BuildingBlock.Messaging.Mongo;
using NovaCore.BuildingBlock.Messaging.Mongo.Configuration;
using NovaCore.BuildingBlock.Messaging.Outbox;
using NovaCore.BuildingBlock.Messaging.Outbox.Configuration;

using NovaCore.Audit.Infrastructure.Messaging.Configuration;
using NovaCore.Audit.Infrastructure.Messaging.Consumers;

namespace NovaCore.Audit.Infrastructure.Messaging;

public static class MessagingExtensions
{
    /// <summary>
    /// Registers the audit consumer, Kafka and the inbox that retries failed messages
    /// </summary>
    /// <remarks>
    /// The use cases must be registered first.
    /// </remarks>
    /// <param name="services">Service collection</param>
    /// <param name="configuration">Configuration</param>
    /// <param name="database">Database of the inbox</param>
    /// <returns>The same collection</returns>
    internal static IServiceCollection AddMessaging(
        this IServiceCollection services,
        IConfiguration configuration,
        IMongoDatabase database)
    {
        services
            .AddOptions<MessagingSourceSettings>()
            .Bind(configuration.GetSection(MessagingSourceSettings.Section))
            .Validate(
                HasSources,
                "Messaging:Sources needs at least one topic prefix and no empty one.")
            .ValidateOnStart();
        services.AddScoped<IIntegrationEventConsumer, AuditEventConsumer>();

        services.AddEventOutbox(configuration, database);
        // The database is shared, so the service keeps its own inbox
        services.AddMongoInbox(new MongoInboxOptions
        {
            Database = database,
            CollectionName = "audit_inbox_messages",
            RetryHistoryCollectionName = "audit_inbox_retry_histories",
        });
        services.AddInbox(ToInboxOptions(configuration));

        return services;
    }

    /// <summary>
    /// Registers Kafka and the outbox that feeds it
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <param name="configuration">Configuration</param>
    /// <returns>The same collection</returns>
    public static IServiceCollection AddEventOutbox(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var database = DependencyInjection.GetDatabase(configuration);

        return services.AddEventOutbox(configuration, database);
    }
    /// <summary>
    /// Registers Kafka and the outbox that feeds it
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <param name="configuration">Configuration</param>
    /// <param name="database">Database of the outbox</param>
    /// <returns>The same collection</returns>
    private static IServiceCollection AddEventOutbox(
        this IServiceCollection services,
        IConfiguration configuration,
        IMongoDatabase database)
    {
        var kafka = configuration
            .GetSection("Kafka")
            .Get<KafkaOptions>() ?? new();
        var outbox = configuration
            .GetSection("Outbox")
            .Get<OutboxOptions>() ?? new();
        outbox.TopicPrefix = ServiceNames.Self;

        services.AddKafkaMessaging(ServiceNames.Self, kafka);
        services.AddMongoOutbox(new MongoOutboxOptions
        {
            Database = database,
            CollectionName = "audit_outbox_messages",
        });
        services.AddOutbox(outbox);

        return services;
    }

    /// <summary>
    /// Whether the sources are usable
    /// </summary>
    /// <param name="settings">Settings</param>
    /// <returns>True when every prefix is filled</returns>
    private static bool HasSources(MessagingSourceSettings settings)
        => settings.Sources.Length > 0
            && settings.Sources.All(x => !string.IsNullOrWhiteSpace(x));

    /// <summary>
    /// Builds inbox options whose retries double from two seconds up to five minutes
    /// </summary>
    /// <param name="configuration">Configuration</param>
    /// <returns>Options, overridden by the Inbox section</returns>
    private static InboxOptions ToInboxOptions(IConfiguration configuration)
    {
        var options = new InboxOptions
        {
            PollingInterval = TimeSpan.FromSeconds(2),
            MaxRetryCount = 8,
            InitialRetryDelay = TimeSpan.FromSeconds(2),
            MaximumRetryDelay = TimeSpan.FromMinutes(5),
        };
        configuration.GetSection("Inbox").Bind(options);

        return options;
    }
}
