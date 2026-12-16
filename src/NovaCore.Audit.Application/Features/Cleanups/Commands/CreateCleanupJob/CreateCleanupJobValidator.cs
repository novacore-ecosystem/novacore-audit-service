using NovaCore.Audit.Application.Features.Cleanups.Common;

namespace NovaCore.Audit.Application.Features.Cleanups.Commands.CreateCleanupJob;

public sealed class CreateCleanupJobValidator : AbstractValidator<CreateCleanupJobCommand>
{
    public CreateCleanupJobValidator(CleanupSettings settings)
    {
        RuleFor(x => x.Rule)
            .SetValidator(new CleanupJobRuleValidator(settings));
    }
}
