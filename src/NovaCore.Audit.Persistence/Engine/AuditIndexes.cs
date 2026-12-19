namespace NovaCore.Audit.Persistence.Engine;

public static class AuditIndexes
{
    /// <summary>
    /// Creates every index of the service; existing ones are left as they are
    /// </summary>
    /// <param name="context">Mongo context</param>
    public static async Task CreateAsync(
        AuditMongoContext context,
        CancellationToken ct = default)
    {
        await context.AuditLogs.Indexes.CreateManyAsync(AuditLogs(), ct);
        await context.CleanupRuns.Indexes.CreateManyAsync(CleanupRuns(), ct);
    }

    /// <summary>
    /// Lists the indexes of the log, one per way it is searched
    /// </summary>
    /// <returns>A collection of indexes</returns>
    internal static CreateIndexModel<AuditLog>[] AuditLogs()
    {
        var keys = Builders<AuditLog>.IndexKeys;

        return
        [
            new(keys.Descending(x => x.OccurredAt)),
            new(keys.Ascending(x => x.TenantId).Descending(x => x.OccurredAt)),
            new(
                keys
                    .Ascending(x => x.TenantId)
                    .Ascending(x => x.RootEntityType)
                    .Ascending(x => x.RootEntityId)
                    .Descending(x => x.OccurredAt)),
            new(
                keys
                    .Ascending(x => x.RootEntityType)
                    .Ascending(x => x.RootEntityId)
                    .Descending(x => x.OccurredAt)),
            new(keys.Ascending(x => x.Service).Descending(x => x.OccurredAt)),
            new(keys.Ascending(x => x.Actor).Descending(x => x.OccurredAt)),
            new(
                keys
                    .Ascending(x => x.CorrelationId)
                    .Descending(x => x.OccurredAt)),
        ];
    }

    /// <summary>
    /// Lists the indexes of the run history
    /// </summary>
    /// <returns>A collection of indexes</returns>
    private static CreateIndexModel<AuditCleanupRun>[] CleanupRuns()
    {
        var keys = Builders<AuditCleanupRun>.IndexKeys;

        return
        [
            new(keys.Descending(x => x.CreatedAt)),
            new(keys.Ascending(x => x.JobId).Descending(x => x.CreatedAt)),
        ];
    }
}
