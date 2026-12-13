using NovaCore.Audit.Application.Features.Cleanups.DTOs;

namespace NovaCore.Audit.Application.Features.Cleanups.Common;

public sealed class CleanupJobRuleValidator : AbstractValidator<CleanupJobRule>
{
    public CleanupJobRuleValidator(CleanupSettings settings)
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(200);
        RuleFor(x => x.RetentionDays)
            .GreaterThanOrEqualTo(settings.MinimumRetentionDays);
        RuleFor(x => x.Schedule)
            .Must(x => CleanupSchedule.IsValid(x!))
            .WithMessage("Schedule must be a cron expression of five fields.")
            .When(x => !string.IsNullOrWhiteSpace(x.Schedule));
    }
}
