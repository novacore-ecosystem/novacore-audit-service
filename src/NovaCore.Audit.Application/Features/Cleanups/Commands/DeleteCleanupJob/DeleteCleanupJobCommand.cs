namespace NovaCore.Audit.Application.Features.Cleanups.Commands.DeleteCleanupJob;

public sealed record DeleteCleanupJobCommand(Guid Id) : ICommand;
