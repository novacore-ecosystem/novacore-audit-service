using NovaCore.Audit.Application.Features.Cleanups.DTOs;

namespace NovaCore.Audit.Application.Features.Cleanups.Commands.UpdateCleanupJob;

public sealed record UpdateCleanupJobCommand(
    Guid Id,
    CleanupJobRule Rule) : ICommand;
