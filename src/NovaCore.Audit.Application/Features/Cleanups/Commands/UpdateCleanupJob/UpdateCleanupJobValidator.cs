using NovaCore.Audit.Application.Features.Cleanups.Common;

namespace NovaCore.Audit.Application.Features.Cleanups.Commands.UpdateCleanupJob;

public sealed class UpdateCleanupJobValidator : AbstractValidator<UpdateCleanupJobCommand>
{
    public UpdateCleanupJobValidator(CleanupSettings settings)
    {
        RuleFor(x => x.Rule)
            .SetValidator(new CleanupJobRuleValidator(settings));
    }
}
