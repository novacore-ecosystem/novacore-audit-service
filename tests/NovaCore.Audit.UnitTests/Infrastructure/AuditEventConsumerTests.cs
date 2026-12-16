using System.Text.Json;

using MediatR;

using Microsoft.Extensions.Options;

using NovaCore.Audit.Application.Features.AuditLogs.Commands.RecordAuditLog;
using NovaCore.Audit.Infrastructure.Messaging.Configuration;
using NovaCore.Audit.Infrastructure.Messaging.Consumers;

namespace NovaCore.Audit.UnitTests.Infrastructure;

public sealed class AuditEventConsumerTests
{
    private readonly ISender _sender = Substitute.For<ISender>();

    [Fact]
    public void Topics_FollowTheSources()
    {
        var consumer = Consumer("account-service", "tenancy-service");

        consumer.Topics.ShouldBe([
            "account-service.auditintegrationevent",
            "tenancy-service.auditintegrationevent",
        ]);
    }

    [Fact]
    public async Task HandleAsync_RecordsTheEventWithItsHeaders()
    {
        RecordAuditLogCommand? sent = null;
        await _sender.Send(
            Arg.Do<RecordAuditLogCommand>(x => sent = x),
            Arg.Any<CancellationToken>());
        var node = new AuditNode(
            Guid.NewGuid(),
            null,
            0,
            "User",
            "1",
            AuditAction.Deleted,
            [new AuditFieldChange("Name", "a", null)],
            []);
        var message = JsonSerializer.Serialize(
            new AuditIntegrationEvent(
                "User",
                "1",
                node,
                new AuditMetadata
                {
                    Service = "Accounts",
                },
                "c"));
        var messageId = Guid.NewGuid();
        var tenantId = Guid.NewGuid();
        var headers = new Dictionary<string, string>
        {
            ["message-id"] = messageId.ToString(),
            ["tenant-id"] = tenantId.ToString(),
            ["actor-id"] = "a",
        };

        await Consumer("account-service").HandleAsync(message, headers);

        sent!.Id.ShouldBe(messageId);
        sent.TenantId.ShouldBe(tenantId);
        sent.AppId.ShouldBeNull();
        sent.ActorId.ShouldBe("a");
        sent.Event.CorrelationId.ShouldBe("c");
        sent.Event.Root.Action.ShouldBe(AuditAction.Deleted);
        sent.Event.Root.Changes.Single().OldValue.ShouldBe("a");
        sent.Event.Metadata!.Service.ShouldBe("Accounts");
    }

    [Fact]
    public async Task HandleAsync_FailsOnAMessageItCannotRead()
    {
        var headers = new Dictionary<string, string>();

        await Should.ThrowAsync<JsonException>(() => Consumer("account-service")
            .HandleAsync("not json", headers));
    }

    /// <summary>
    /// Builds a consumer of the given sources
    /// </summary>
    /// <param name="sources">Topic prefixes</param>
    /// <returns>The consumer</returns>
    private AuditEventConsumer Consumer(params string[] sources)
        => new(
            _sender,
            Options.Create(new MessagingSourceSettings
            {
                Sources = sources,
            }));
}
