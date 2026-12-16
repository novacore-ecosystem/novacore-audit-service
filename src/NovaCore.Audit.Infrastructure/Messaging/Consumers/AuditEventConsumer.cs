using System.Text.Json;
using System.Text.Json.Serialization;

using NovaCore.BuildingBlock.Messaging.Abstractions;
using NovaCore.BuildingBlock.Messaging.Audit;

using NovaCore.Audit.Application.Features.AuditLogs.Commands.RecordAuditLog;
using NovaCore.Audit.Infrastructure.Messaging.Configuration;

namespace NovaCore.Audit.Infrastructure.Messaging.Consumers;

/// <summary>
/// Records the audit events of every source; a message it cannot store fails, so the inbox retries it
/// </summary>
public sealed class AuditEventConsumer(
    ISender sender,
    IOptions<MessagingSourceSettings> sources) : IIntegrationEventConsumer
{
    private static readonly JsonSerializerOptions _serializerOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        Converters = { new JsonStringEnumConverter() },
    };

    public IEnumerable<string> Topics => sources.Value.Sources.Select(ToTopic);

    public async Task HandleAsync(
        string message,
        IReadOnlyDictionary<string, string> headers,
        CancellationToken ct = default)
    {
        var auditEvent = JsonSerializer.Deserialize<AuditIntegrationEvent>(
            message,
            _serializerOptions)
            ?? throw new InvalidOperationException("The message is not an audit event.");

        // Only a message published through an outbox has an id to recognise a redelivery by
        var id = ReadGuid(headers, "message-id") ?? Guid.CreateVersion7();
        var command = new RecordAuditLogCommand(
            id,
            ReadGuid(headers, "tenant-id"),
            ReadGuid(headers, "app-id"),
            headers.GetValueOrDefault("actor-id"),
            auditEvent);

        await sender.Send(command, ct);
    }

    /// <summary>
    /// Names the topic a source publishes its audit events to
    /// </summary>
    /// <param name="source">Topic prefix</param>
    /// <returns>The topic</returns>
    private static string ToTopic(string source)
        => $"{source}.{nameof(AuditIntegrationEvent).ToLowerInvariant()}";

    /// <summary>
    /// Reads a header holding a guid
    /// </summary>
    /// <param name="headers">Message headers</param>
    /// <param name="name">Header name</param>
    /// <returns>The guid, or null when absent or invalid</returns>
    private static Guid? ReadGuid(
        IReadOnlyDictionary<string, string> headers,
        string name)
        => Guid.TryParse(headers.GetValueOrDefault(name), out var value)
            ? value
            : null;
}
