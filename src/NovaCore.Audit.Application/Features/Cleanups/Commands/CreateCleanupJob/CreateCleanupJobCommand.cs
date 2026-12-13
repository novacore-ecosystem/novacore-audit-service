using NovaCore.Audit.Application.Features.Cleanups.DTOs;

namespace NovaCore.Audit.Application.Features.Cleanups.Commands.CreateCleanupJob;

public sealed record CreateCleanupJobCommand(
    CleanupJobRule Rule,
    bool Enabled) : ICommand<Guid>;
