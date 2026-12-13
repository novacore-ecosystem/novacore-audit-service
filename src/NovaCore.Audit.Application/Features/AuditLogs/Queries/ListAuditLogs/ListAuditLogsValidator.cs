using NovaCore.Audit.Application.Features.AuditLogs.Common;

namespace NovaCore.Audit.Application.Features.AuditLogs.Queries.ListAuditLogs;

public sealed class ListAuditLogsValidator : AbstractValidator<ListAuditLogsQuery>
{
    public ListAuditLogsValidator()
    {
        RuleFor(x => x.Page).GreaterThanOrEqualTo(1);
        RuleFor(x => x.PageSize).InclusiveBetween(1, PageLimits.MaxPageSize);
    }
}
