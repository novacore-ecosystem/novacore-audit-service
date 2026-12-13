using NovaCore.Audit.Application.Features.AuditLogs.Common;

namespace NovaCore.Audit.Application.Features.AuditLogs.Queries.GetEntityHistory;

public sealed class GetEntityHistoryValidator : AbstractValidator<GetEntityHistoryQuery>
{
    public GetEntityHistoryValidator()
    {
        RuleFor(x => x.RootEntityType).NotEmpty();
        RuleFor(x => x.RootEntityId).NotEmpty();
        RuleFor(x => x.Page).GreaterThanOrEqualTo(1);
        RuleFor(x => x.PageSize).InclusiveBetween(1, PageLimits.MaxPageSize);
    }
}
