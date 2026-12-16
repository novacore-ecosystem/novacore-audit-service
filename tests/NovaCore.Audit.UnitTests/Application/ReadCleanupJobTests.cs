using NovaCore.Audit.Application.Abstractions.Persistence.Cleanups;
using NovaCore.Audit.Application.Abstractions.Tenancy;
using NovaCore.Audit.Application.Features.Cleanups.Queries.GetCleanupJob;
using NovaCore.Audit.Application.Features.Cleanups.Queries.ListCleanupJobs;
using NovaCore.Audit.Domain.Cleanups;
using NovaCore.BuildingBlock.Application.Exceptions;

namespace NovaCore.Audit.UnitTests.Application;

public sealed class ReadCleanupJobTests
{
    private readonly ICleanupJobReadService _readService = Substitute.For<ICleanupJobReadService>();
    private readonly ITenantContext _tenantContext = Substitute.For<ITenantContext>();

    [Fact]
    public async Task List_ShowsARequestedRun()
    {
        _readService
            .ListAsync(Arg.Any<CancellationToken>())
            .Returns([new AuditCleanupJob
            {
                Name = "old",
                RunRequestedBy = "a",
            }]);

        var jobs = await new ListCleanupJobsHandler(
            _readService,
            _tenantContext).Handle(new ListCleanupJobsQuery());

        jobs.Single().RunRequested.ShouldBeTrue();
    }

    [Fact]
    public async Task Get_IsRefusedToATenant()
    {
        var job = CleanupFixture.GivenJob(_readService);
        _tenantContext.TenantId.Returns(Guid.NewGuid());
        var handler = new GetCleanupJobHandler(_readService, _tenantContext);

        await Should.ThrowAsync<ForbiddenException>(() => handler.Handle(
            new GetCleanupJobQuery(job.Id)));
    }
}
