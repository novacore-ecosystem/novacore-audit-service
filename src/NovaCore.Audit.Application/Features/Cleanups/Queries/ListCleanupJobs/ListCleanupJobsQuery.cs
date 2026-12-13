using NovaCore.Audit.Application.Features.Cleanups.DTOs;

namespace NovaCore.Audit.Application.Features.Cleanups.Queries.ListCleanupJobs;

public sealed record ListCleanupJobsQuery : IQuery<IReadOnlyList<CleanupJobDto>>;
