namespace NovaCore.Audit.Application.Abstractions.Persistence.AuditLogs;

public interface IAuditLogWriteService
{
    /// <summary>
    /// Appends an entry; an entry whose id is already stored is left as it is.
    /// </summary>
    /// <param name="entry">Audit log entry</param>
    Task AddAsync(
        AuditLog entry,
        CancellationToken ct = default);
}
