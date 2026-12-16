using NovaCore.Audit.Application.Abstractions.Persistence.Cleanups;

namespace NovaCore.Audit.Persistence.Contexts.Cleanups.Write;

public sealed class CleanupJobWriteService(
    AuditMongoContext context,
    TimeProvider timeProvider) : ICleanupJobWriteService
{
    public async Task AddAsync(
        AuditCleanupJob job,
        CancellationToken ct = default)
    {
        await context.CleanupJobs.InsertOneAsync(job, cancellationToken: ct);
    }

    public async Task UpdateRuleAsync(
        AuditCleanupJob job,
        CancellationToken ct = default)
    {
        var update = Builders<AuditCleanupJob>.Update
            .Set(x => x.Name, job.Name)
            .Set(x => x.RetentionDays, job.RetentionDays)
            .Set(x => x.Service, job.Service)
            .Set(x => x.TenantId, job.TenantId)
            .Set(x => x.RootEntityType, job.RootEntityType)
            .Set(x => x.Schedule, job.Schedule)
            .Set(x => x.NextRunAt, job.NextRunAt)
            .Set(x => x.UpdatedBy, job.UpdatedBy);

        await UpdateAsync(job.Id, update, ct);
    }

    public async Task SetEnabledAsync(
        Guid id,
        bool enabled,
        DateTime? nextRunAt,
        string? updatedBy,
        CancellationToken ct = default)
    {
        var update = Builders<AuditCleanupJob>.Update
            .Set(x => x.Enabled, enabled)
            .Set(x => x.NextRunAt, nextRunAt)
            .Set(x => x.UpdatedBy, updatedBy);

        await UpdateAsync(id, update, ct);
    }

    public async Task RequestRunAsync(
        Guid id,
        string requestedBy,
        CancellationToken ct = default)
    {
        var update = Builders<AuditCleanupJob>.Update
            .Set(x => x.RunRequestedBy, requestedBy);

        await UpdateAsync(id, update, ct);
    }

    public async Task CompleteRunAsync(
        Guid id,
        DateTime ranAt,
        DateTime? nextRunAt,
        CancellationToken ct = default)
    {
        var update = Builders<AuditCleanupJob>.Update
            .Set(x => x.LastRunAt, ranAt)
            .Set(x => x.NextRunAt, nextRunAt)
            .Set(x => x.RunRequestedBy, null);

        await UpdateAsync(id, update, ct);
    }

    public async Task DeleteAsync(
        Guid id,
        CancellationToken ct = default)
    {
        await context.CleanupJobs.DeleteOneAsync(x => x.Id == id, ct);
    }

    /// <summary>
    /// Applies a change to one job and stamps the update time
    /// </summary>
    /// <param name="id">Job id</param>
    /// <param name="update">Change</param>
    private async Task UpdateAsync(
        Guid id,
        UpdateDefinition<AuditCleanupJob> update,
        CancellationToken ct)
    {
        var stamped = update.Touch(timeProvider.GetUtcNow().UtcDateTime);

        await context.CleanupJobs.UpdateOneAsync(
            x => x.Id == id,
            stamped,
            cancellationToken: ct);
    }
}
