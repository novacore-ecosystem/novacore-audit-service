using NovaCore.Audit.Application.Abstractions.Persistence.Cleanups;
using NovaCore.Audit.Application.Abstractions.Tenancy;
using NovaCore.Audit.Application.Features.Cleanups.Commands.DeleteCleanupJob;
using NovaCore.BuildingBlock.Application.Exceptions;

namespace NovaCore.Audit.UnitTests.Application;

public sealed class DeleteCleanupJobTests
{
    [Fact]
    public async Task Handle_DeletesTheJobOnlyForAnOperator()
    {
        var readService = Substitute.For<ICleanupJobReadService>();
        var writeService = Substitute.For<ICleanupJobWriteService>();
        var tenantContext = Substitute.For<ITenantContext>();
        var job = CleanupFixture.GivenJob(readService);
        var handler = new DeleteCleanupJobHandler(
            readService,
            writeService,
            tenantContext);

        await handler.Handle(new DeleteCleanupJobCommand(job.Id));
        tenantContext.TenantId.Returns(Guid.NewGuid());

        await Should.ThrowAsync<ForbiddenException>(() => handler.Handle(
            new DeleteCleanupJobCommand(job.Id)));
        await writeService
            .Received(1)
            .DeleteAsync(job.Id, Arg.Any<CancellationToken>());
    }
}
