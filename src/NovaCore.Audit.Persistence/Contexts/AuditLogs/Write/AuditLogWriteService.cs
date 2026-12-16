using NovaCore.Audit.Application.Abstractions.Persistence.AuditLogs;

namespace NovaCore.Audit.Persistence.Contexts.AuditLogs.Write;

public sealed class AuditLogWriteService(
    AuditMongoContext context) : IAuditLogWriteService
{
    public async Task AddAsync(
        AuditLog entry,
        CancellationToken ct = default)
    {
        try
        {
            await context.AuditLogs.InsertOneAsync(
                entry,
                cancellationToken: ct);
        }
        catch (MongoWriteException error) when (error.WriteError.Category == ServerErrorCategory.DuplicateKey)
        {
            // The same message was delivered again
        }
    }
}
