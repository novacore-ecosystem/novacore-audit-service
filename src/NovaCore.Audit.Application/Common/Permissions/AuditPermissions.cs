namespace NovaCore.Audit.Application.Common.Permissions;

/// <summary>
/// Permission keys of this service
/// </summary>
public static class AuditPermissions
{
    public static class AuditLog
    {
        /// <summary>Read the audit log and dead letters</summary>
        public const string View = "audit-service:audit-logs:view";
        /// <summary>Run failed events again</summary>
        public const string Retry = "audit-service:audit-logs:retry";
    }

    /// <summary>
    /// Cleanup jobs
    /// </summary>
    public static class CleanupJob
    {
        /// <summary>Read</summary>
        public const string View = "audit-service:cleanup-jobs:view";
        /// <summary>Create</summary>
        public const string Create = "audit-service:cleanup-jobs:create";
        /// <summary>Change</summary>
        public const string Update = "audit-service:cleanup-jobs:update";
        /// <summary>Delete</summary>
        public const string Delete = "audit-service:cleanup-jobs:delete";
        /// <summary>Run now</summary>
        public const string Run = "audit-service:cleanup-jobs:run";
    }
}
