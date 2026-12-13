namespace NovaCore.Audit.Application.Features.AuditLogs.Commands.RecordAuditLog;

public sealed class RecordAuditLogValidator : AbstractValidator<RecordAuditLogCommand>
{
    public RecordAuditLogValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.Event.RootEntityType).NotEmpty();
        RuleFor(x => x.Event.RootEntityId).NotEmpty();
        RuleFor(x => x.Event.Root).NotNull();
    }
}
