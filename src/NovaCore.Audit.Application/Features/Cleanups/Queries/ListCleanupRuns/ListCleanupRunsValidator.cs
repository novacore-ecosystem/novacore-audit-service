using NovaCore.Audit.Application.Features.AuditLogs.Common;

namespace NovaCore.Audit.Application.Features.Cleanups.Queries.ListCleanupRuns;

public sealed class ListCleanupRunsValidator : AbstractValidator<ListCleanupRunsQuery>
{
    public ListCleanupRunsValidator()
    {
        RuleFor(x => x.Page).GreaterThanOrEqualTo(1);
        RuleFor(x => x.PageSize).InclusiveBetween(1, PageLimits.MaxPageSize);
    }
}
