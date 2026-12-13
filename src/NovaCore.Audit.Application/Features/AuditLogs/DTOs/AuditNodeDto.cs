namespace NovaCore.Audit.Application.Features.AuditLogs.DTOs;

public sealed record AuditNodeDto(
    Guid NodeId,
    Guid? ParentNodeId,
    int Depth,
    string EntityType,
    string EntityId,
    AuditAction Action,
    IReadOnlyList<AuditChangeDto> Changes,
    IReadOnlyList<AuditNodeDto> Children)
{
    /// <summary>
    /// Copies a stored node with everything below it.
    /// </summary>
    /// <param name="node">Stored node</param>
    /// <returns>The DTO</returns>
    public static AuditNodeDto From(AuditLogNode node)
        => new(
            node.NodeId,
            node.ParentNodeId,
            node.Depth,
            node.EntityType,
            node.EntityId,
            node.Action,
            [.. node.Changes.Select(AuditChangeDto.From)],
            [.. node.Children.Select(From)]);
}
