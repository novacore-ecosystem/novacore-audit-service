namespace NovaCore.Audit.Application.Features.AuditLogs.DTOs;

public sealed record AuditChangeDto(
    string PropertyName,
    string? OldValue,
    string? NewValue)
{
    /// <summary>
    /// Copies a stored change.
    /// </summary>
    /// <param name="change">Stored change</param>
    /// <returns>The DTO</returns>
    public static AuditChangeDto From(AuditLogChange change)
        => new(
            change.PropertyName,
            change.OldValue,
            change.NewValue);
}
