using NovaCore.BuildingBlock.Persistence.Mongo.MongoContext;

namespace NovaCore.Audit.Persistence.Engine;

public sealed class AuditMongoContext(
    IMongoDatabase database) : MongoContextBase(database)
{
    /// <summary>The audit log</summary>
    public IMongoCollection<AuditLog> AuditLogs => Database.GetCollection<AuditLog>("audit_logs");
    /// <summary>Cleanup jobs</summary>
    public IMongoCollection<AuditCleanupJob> CleanupJobs => Database.GetCollection<AuditCleanupJob>("audit_cleanup_jobs");
    /// <summary>History of cleanup runs</summary>
    public IMongoCollection<AuditCleanupRun> CleanupRuns => Database.GetCollection<AuditCleanupRun>("audit_cleanup_runs");
}
