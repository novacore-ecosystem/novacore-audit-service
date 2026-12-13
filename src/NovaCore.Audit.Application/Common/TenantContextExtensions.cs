using NovaCore.Audit.Application.Abstractions.Tenancy;

namespace NovaCore.Audit.Application.Common;

public static class TenantContextExtensions
{
    /// <summary>
    /// Refuses a caller that belongs to a tenant.
    /// </summary>
    /// <param name="tenantContext">Tenant of the caller</param>
    public static void EnsurePlatformOperator(this ITenantContext tenantContext)
    {
        if (tenantContext.TenantId is not null)
            throw new ForbiddenException("Only a platform operator may do this.");
    }
}
