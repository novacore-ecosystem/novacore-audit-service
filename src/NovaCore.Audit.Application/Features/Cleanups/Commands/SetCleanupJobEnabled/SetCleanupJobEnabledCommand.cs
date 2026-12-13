namespace NovaCore.Audit.Application.Features.Cleanups.Commands.SetCleanupJobEnabled;

public sealed record SetCleanupJobEnabledCommand(
    Guid Id,
    bool Enabled) : ICommand;
