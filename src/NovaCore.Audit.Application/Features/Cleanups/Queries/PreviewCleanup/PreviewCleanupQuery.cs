using NovaCore.Audit.Application.Features.Cleanups.DTOs;

namespace NovaCore.Audit.Application.Features.Cleanups.Queries.PreviewCleanup;

public sealed record PreviewCleanupQuery(
    int RetentionDays,
    string? Service,
    Guid? TenantId,
    string? RootEntityType) : IQuery<CleanupPreviewDto>;
