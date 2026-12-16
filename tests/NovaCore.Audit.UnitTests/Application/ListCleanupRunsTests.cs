using NovaCore.Audit.Application.Abstractions.Persistence.Cleanups;
using NovaCore.Audit.Application.Abstractions.Tenancy;
using NovaCore.Audit.Application.Features.Cleanups.Queries.ListCleanupRuns;
using NovaCore.Audit.Domain.Cleanups;
using NovaCore.BuildingBlock.Application.Abstractions.Common;

namespace NovaCore.Audit.UnitTests.Application;

public sealed class ListCleanupRunsTests
{
    [Fact]
    public async Task Handle_ReturnsTheRunsOfAJob()
    {
        var jobId = Guid.NewGuid();
        var readService = Substitute.For<ICleanupRunReadService>();
        var run = new AuditCleanupRun
        {
            JobId = jobId,
            JobName = "old",
            DeletedCount = 3,
        };
        readService
            .SearchAsync(
                jobId,
                1,
                20,
                Arg.Any<CancellationToken>())
            .Returns(PaginatedResult<AuditCleanupRun>.Create(
                [run],
                1,
                20,
                1));
        var handler = new ListCleanupRunsHandler(
            readService,
            Substitute.For<ITenantContext>());

        var result = await handler.Handle(
            new ListCleanupRunsQuery(jobId, 1, 20));

        result.Items.Single().DeletedCount.ShouldBe(3);
    }
}
