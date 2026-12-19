using NovaCore.Audit.Application.Features.Cleanups.Common;

namespace NovaCore.Audit.Application.Features.Cleanups.Queries.PreviewCleanup;

public sealed class PreviewCleanupValidator : AbstractValidator<PreviewCleanupQuery>
{
    public PreviewCleanupValidator(CleanupSettings settings)
    {
        RuleFor(x => x.RetentionDays)
            .GreaterThanOrEqualTo(settings.MinimumRetentionDays);
    }
}
