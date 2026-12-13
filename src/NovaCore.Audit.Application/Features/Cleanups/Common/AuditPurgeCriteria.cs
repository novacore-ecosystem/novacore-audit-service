namespace NovaCore.Audit.Application.Features.Cleanups.Common;

/// <param name="Before">Only entries that happened before this time (UTC)</param>
/// <param name="Service">Only entries of this service</param>
/// <param name="TenantId">Only entries of this tenant</param>
/// <param name="RootEntityType">Only entries of this root record type</param>
public sealed record AuditPurgeCriteria(
    DateTime Before,
    string? Service,
    Guid? TenantId,
    string? RootEntityType);
