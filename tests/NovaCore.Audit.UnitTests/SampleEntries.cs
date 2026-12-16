using NovaCore.Audit.Domain.AuditLogs;

namespace NovaCore.Audit.UnitTests;

public static class SampleEntries
{
    /// <summary>
    /// Builds a stored entry with one change
    /// </summary>
    /// <param name="actor">Actor id</param>
    /// <returns>The entry</returns>
    public static AuditLog Create(string? actor = null)
        => new()
        {
            Id = Guid.NewGuid(),
            Actor = actor,
            RootEntityType = "User",
            RootEntityId = "1",
            Root = new AuditLogNode
            {
                EntityType = "User",
                EntityId = "1",
                Changes = [new AuditLogChange
                {
                    PropertyName = "Name",
                    OldValue = "a",
                    NewValue = "b",
                }],
            },
        };
}
