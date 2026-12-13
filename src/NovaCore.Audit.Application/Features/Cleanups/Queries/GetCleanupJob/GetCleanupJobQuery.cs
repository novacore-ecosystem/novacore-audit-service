using NovaCore.Audit.Application.Features.Cleanups.DTOs;

namespace NovaCore.Audit.Application.Features.Cleanups.Queries.GetCleanupJob;

public sealed record GetCleanupJobQuery(Guid Id) : IQuery<CleanupJobDto>;
