using NovaCore.Audit.Application.Abstractions.Persistence.Cleanups;
using NovaCore.Audit.Application.Abstractions.Tenancy;
using NovaCore.Audit.Application.Features.Cleanups.Commands.UpdateCleanupJob;
using NovaCore.Audit.Application.Features.Cleanups.DTOs;
using NovaCore.BuildingBlock.Application.Abstractions.Services;
using NovaCore.BuildingBlock.Application.Exceptions;

namespace NovaCore.Audit.UnitTests.Application;

public sealed class UpdateCleanupJobTests
{
    private readonly ICleanupJobReadService _readService = Substitute.For<ICleanupJobReadService>();
    private readonly ICleanupJobWriteService _writeService = Substitute.For<ICleanupJobWriteService>();

    [Fact]
    public async Task Handle_SavesTheNewRuleAndReschedules()
    {
        var job = CleanupFixture.GivenJob(_readService);
        var rule = new CleanupJobRule
        {
            Name = "new",
            RetentionDays = 180,
            Schedule = "0 3 * * *",
        };

        await HandleAsync(new UpdateCleanupJobCommand(job.Id, rule));

        job.RetentionDays.ShouldBe(180);
        job.NextRunAt.ShouldBe(
            new DateTime(
                2026,
                2,
                1,
                3,
                0,
                0,
                DateTimeKind.Utc));
        await _writeService
            .Received()
            .UpdateRuleAsync(job, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_RefusesAnUnknownJob()
    {
        var rule = new CleanupJobRule
        {
            Name = "new",
            RetentionDays = 180,
        };

        await Should.ThrowAsync<NotFoundException>(() => HandleAsync(
            new UpdateCleanupJobCommand(Guid.NewGuid(), rule)));
    }

    /// <summary>
    /// Runs the command
    /// </summary>
    /// <param name="command">Command</param>
    private Task HandleAsync(UpdateCleanupJobCommand command)
    {
        var handler = new UpdateCleanupJobHandler(
            _readService,
            _writeService,
            Substitute.For<ICurrentUserService>(),
            Substitute.For<ITenantContext>(),
            CleanupFixture.Clock());

        return handler.Handle(command);
    }
}
