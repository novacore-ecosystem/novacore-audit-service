using NovaCore.Audit.Application.Features.Cleanups.DTOs;

namespace NovaCore.Audit.Application.Features.Cleanups.Queries.ListCleanupRuns;

public sealed record ListCleanupRunsQuery(
    Guid? JobId,
    int Page,
    int PageSize) : IQuery<PaginatedResult<CleanupRunDto>>;
