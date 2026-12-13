using NovaCore.Audit.Application.Abstractions.Persistence.AuditLogs;

namespace NovaCore.Audit.Application.Features.AuditLogs.Commands.RecordAuditLog;

public sealed class RecordAuditLogHandler(
    IAuditLogWriteService writeService) : ICommandHandler<RecordAuditLogCommand>
{
    public async Task Handle(
        RecordAuditLogCommand request,
        CancellationToken ct = default)
    {
        var message = request.Event;
        var metadata = message.Metadata;

        var entry = new AuditLog
        {
            Id = request.Id,
            TenantId = request.TenantId,
            AppId = request.AppId,
            Service = metadata?.Service ?? request.Source,
            Actor = request.ActorId ?? metadata?.Actor,
            CorrelationId = message.CorrelationId,
            Metadata = ToMetadata(metadata),
            RootEntityType = message.RootEntityType,
            RootEntityId = message.RootEntityId,
            RootAction = message.Root.Action,
            Root = ToNode(message.Root),
            OccurredAt = message.PublishedAt.ToUniversalTime(),
        };

        await writeService.AddAsync(entry, ct);
    }

    /// <summary>
    /// Copies a node of the event with everything below it.
    /// </summary>
    /// <param name="node">Node of the event</param>
    /// <returns>The stored node</returns>
    private static AuditLogNode ToNode(AuditNode node)
        => new()
        {
            NodeId = node.NodeId,
            ParentNodeId = node.ParentNodeId,
            Depth = node.Depth,
            EntityType = node.EntityType,
            EntityId = node.EntityId,
            Action = node.Action,
            Changes = [.. (node.Changes ?? []).Select(ToChange)],
            Children = [.. (node.Children ?? []).Select(ToNode)],
        };

    /// <summary>
    /// Copies one changed value.
    /// </summary>
    /// <param name="change">Change of the event</param>
    /// <returns>The stored change</returns>
    private static AuditLogChange ToChange(AuditFieldChange change)
        => new()
        {
            PropertyName = change.PropertyName,
            OldValue = change.OldValue,
            NewValue = change.NewValue,
        };

    /// <summary>
    /// Copies the request details.
    /// </summary>
    /// <param name="metadata">Metadata of the event</param>
    /// <returns>The stored details, or null when the event has none</returns>
    private static AuditLogMetadata? ToMetadata(AuditMetadata? metadata)
        => metadata is null
            ? null
            : new()
            {
                ClientIp = metadata.ClientIp,
                UserAgent = metadata.UserAgent,
                BusinessAction = metadata.BusinessAction,
                Reason = metadata.Reason,
                RequestPath = metadata.RequestPath,
                TraceId = metadata.TraceId,
            };
}
