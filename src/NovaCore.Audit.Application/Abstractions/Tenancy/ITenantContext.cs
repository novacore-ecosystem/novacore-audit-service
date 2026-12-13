namespace NovaCore.Audit.Application.Abstractions.Tenancy;

public interface ITenantContext
{
    /// <summary>Tenant of the caller; empty for a platform operator.</summary>
    Guid? TenantId { get; }
}
