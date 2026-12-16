using NovaCore.Audit.Application.Abstractions.Persistence.Cleanups;
using NovaCore.Audit.Application.Abstractions.Tenancy;
using NovaCore.Audit.Application.Features.Cleanups.Commands.RunCleanupJob;
using NovaCore.Audit.Application.Features.Cleanups.Common;
using NovaCore.BuildingBlock.Application.Abstractions.Services;
using NovaCore.BuildingBlock.Application.Exceptions;

namespace NovaCore.Audit.UnitTests.Application;

public sealed class RunCleanupJobTests
{
    private readonly ICleanupJobReadService _readService = Substitute.For<ICleanupJobReadService>();
    private readonly ICleanupJobWriteService _writeService = Substitute.For<ICleanupJobWriteService>();
    private readonly ICurrentUserService _currentUser = Substitute.For<ICurrentUserService>();

    [Fact]
    public async Task Handle_QueuesARunForTheOperator()
    {
        var job = CleanupFixture.GivenJob(_readService);
        var userId = Guid.NewGuid();
        _currentUser.GetUserId().Returns(userId);

        await HandleAsync(job.Id, new CleanupSettings());

        await _writeService
            .Received()
            .RequestRunAsync(
                job.Id,
                userId.ToString(),
                Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_RefusesWhileCleanupIsOff()
    {
        var job = CleanupFixture.GivenJob(_readService);
        var settings = new CleanupSettings
        {
            Enabled = false,
        };

        await Should.ThrowAsync<ConflictException>(() => HandleAsync(
            job.Id,
            settings));
    }

    /// <summary>
    /// Runs the command
    /// </summary>
    /// <param name="id">Job id</param>
    /// <param name="settings">Cleanup settings</param>
    private Task HandleAsync(
        Guid id,
        CleanupSettings settings)
    {
        var handler = new RunCleanupJobHandler(
            _readService,
            _writeService,
            _currentUser,
            Substitute.For<ITenantContext>(),
            settings);

        return handler.Handle(new RunCleanupJobCommand(id));
    }
}
