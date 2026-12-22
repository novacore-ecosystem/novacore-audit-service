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
        /// <summary>Retry dead letters and manage cleanup jobs</summary>
        public const string Manage = "audit-service:audit-logs:manage";
    }
}
