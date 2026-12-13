using NovaCore.Audit.Application.Abstractions.Persistence.Cleanups;
using NovaCore.Audit.Application.Abstractions.Tenancy;
using NovaCore.Audit.Application.Features.Cleanups.Commands.SetCleanupJobEnabled;
using NovaCore.BuildingBlock.Application.Abstractions.Services;

namespace NovaCore.Audit.UnitTests.Application;

public sealed class SetCleanupJobEnabledTests
{
    [Theory]
    [InlineData(true, true)]
    [InlineData(false, false)]
    public async Task Handle_SchedulesOnlyAnEnabledJob(
        bool enabled,
        bool scheduled)
    {
        var readService = Substitute.For<ICleanupJobReadService>();
        var writeService = Substitute.For<ICleanupJobWriteService>();
        var job = CleanupFixture.GivenJob(readService, "0 3 * * *");
        var handler = new SetCleanupJobEnabledHandler(
            readService,
            writeService,
            Substitute.For<ICurrentUserService>(),
            Substitute.For<ITenantContext>(),
            CleanupFixture.Clock());

        await handler.Handle(new SetCleanupJobEnabledCommand(job.Id, enabled));

        await writeService.Received().SetEnabledAsync(
            job.Id,
            enabled,
            Arg.Is<DateTime?>(x => x.HasValue == scheduled),
            null,
            Arg.Any<CancellationToken>());
    }
}
