using NovaCore.Audit.Application.Abstractions.Persistence.AuditLogs;
using NovaCore.Audit.Application.Features.AuditLogs.Commands.RecordAuditLog;
using NovaCore.Audit.Domain.AuditLogs;

namespace NovaCore.Audit.UnitTests.Application;

public sealed class RecordAuditLogTests
{
    private readonly IAuditLogWriteService _writeService = Substitute.For<IAuditLogWriteService>();

    [Fact]
    public async Task Handle_StoresTheWholeTreeUnderTheMessageId()
    {
        var child = Node("Address", 1, []);
        var command = Command(
            Node("User", 0, [child]),
            new AuditMetadata
            {
                Actor = "from-event",
                Service = "Accounts",
                ClientIp = "ip",
            },
            "from-header");

        var entry = await RecordAsync(command);

        entry.Id.ShouldBe(command.Id);
        entry.TenantId.ShouldBe(command.TenantId);
        entry.RootAction.ShouldBe(AuditAction.Updated);
        entry.Service.ShouldBe("Accounts");
        entry.Actor.ShouldBe("from-header");
        entry.Metadata!.ClientIp.ShouldBe("ip");
        entry.Root.Children.Single().EntityType.ShouldBe("Address");
        entry.Root.Changes.Single().NewValue.ShouldBe("b");
    }

    [Fact]
    public async Task Handle_FallsBackToTheActorOfTheEvent()
    {
        var command = Command(
            Node("User", 0, []),
            new AuditMetadata
            {
                Actor = "from-event",
            },
            null);

        var entry = await RecordAsync(command);

        entry.Actor.ShouldBe("from-event");
        entry.Service.ShouldBeNull();
    }

    [Fact]
    public void Validator_RefusesAnEventWithoutARootRecord()
    {
        var command = Command(
            Node("User", 0, []),
            null,
            null);
        var broken = command with { Event = command.Event with { RootEntityId = "" } };

        new RecordAuditLogValidator().Validate(broken).IsValid.ShouldBeFalse();
    }

    /// <summary>
    /// Records a command and returns what was stored
    /// </summary>
    /// <param name="command">Command</param>
    /// <returns>The stored entry</returns>
    private async Task<AuditLog> RecordAsync(RecordAuditLogCommand command)
    {
        AuditLog? stored = null;
        await _writeService.AddAsync(
            Arg.Do<AuditLog>(x => stored = x),
            Arg.Any<CancellationToken>());

        await new RecordAuditLogHandler(_writeService).Handle(command);

        return stored!;
    }

    /// <summary>
    /// Builds a command around a tree
    /// </summary>
    /// <param name="root">Root node</param>
    /// <param name="metadata">Event metadata</param>
    /// <param name="actorId">Actor header</param>
    /// <returns>The command</returns>
    private static RecordAuditLogCommand Command(
        AuditNode root,
        AuditMetadata? metadata,
        string? actorId)
    {
        var message = new AuditIntegrationEvent(
            "User",
            "1",
            root,
            metadata);

        return new RecordAuditLogCommand(
            Guid.NewGuid(),
            Guid.NewGuid(),
            null,
            actorId,
            message);
    }

    /// <summary>
    /// Builds a changed node
    /// </summary>
    /// <param name="type">Record type</param>
    /// <param name="depth">Depth</param>
    /// <param name="children">Child nodes</param>
    /// <returns>The node</returns>
    private static AuditNode Node(
        string type,
        int depth,
        AuditNode[] children)
        => new(
            Guid.NewGuid(),
            null,
            depth,
            type,
            "1",
            AuditAction.Updated,
            [new AuditFieldChange("Name", "a", "b")],
            children);
}
