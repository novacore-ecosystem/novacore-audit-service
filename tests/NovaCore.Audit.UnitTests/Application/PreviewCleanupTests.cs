using NovaCore.Audit.Application.Abstractions.Persistence.AuditLogs;
using NovaCore.Audit.Application.Abstractions.Tenancy;
using NovaCore.Audit.Application.Features.Cleanups.Common;
using NovaCore.Audit.Application.Features.Cleanups.Queries.PreviewCleanup;

namespace NovaCore.Audit.UnitTests.Application;

public sealed class PreviewCleanupTests
{
    [Fact]
    public async Task Handle_CountsWithoutDeleting()
    {
        var purgeService = Substitute.For<IAuditLogPurgeService>();
        var criteria = new AuditPurgeCriteria(
            CleanupFixture.Now.UtcDateTime.AddDays(-90),
            "account-service",
            null,
            null);
        purgeService
            .CountAsync(criteria, Arg.Any<CancellationToken>())
            .Returns(7);
        var handler = new PreviewCleanupHandler(
            purgeService,
            Substitute.For<ITenantContext>(),
            CleanupFixture.Clock());

        var preview = await handler.Handle(
            new PreviewCleanupQuery(
                90,
                "account-service",
                null,
                " "));

        preview.MatchingCount.ShouldBe(7);
        await purgeService
            .DidNotReceive()
            .DeleteBatchAsync(
                Arg.Any<AuditPurgeCriteria>(),
                Arg.Any<int>(),
                Arg.Any<CancellationToken>());
    }
}
