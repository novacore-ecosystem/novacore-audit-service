using NovaCore.Audit.Application.Abstractions.Persistence.AuditLogs;
using NovaCore.Audit.Application.Abstractions.Services;
using NovaCore.Audit.Application.Abstractions.Tenancy;
using NovaCore.Audit.Application.Features.AuditLogs.DTOs;
using NovaCore.Audit.Application.Features.AuditLogs.Queries.GetEntityHistory;
using NovaCore.Audit.Domain.AuditLogs;
using NovaCore.BuildingBlock.Application.Abstractions.Common;

namespace NovaCore.Audit.UnitTests.Application;

public sealed class GetEntityHistoryTests
{
    [Fact]
    public async Task Handle_ReadsTheRecordWithinTheTenant()
    {
        var tenantId = Guid.NewGuid();
        var readService = Substitute.For<IAuditLogReadService>();
        var actorDirectory = Substitute.For<IActorDirectory>();
        var tenantContext = Substitute.For<ITenantContext>();
        tenantContext.TenantId.Returns(tenantId);
        actorDirectory
            .GetNamesAsync(
                Arg.Any<IReadOnlyCollection<string>>(),
                Arg.Any<CancellationToken>())
            .Returns(new Dictionary<string, string>());
        readService
            .SearchWithChangesAsync(
                Arg.Any<AuditLogFilter>(),
                Arg.Any<int>(),
                Arg.Any<int>(),
                Arg.Any<CancellationToken>())
            .Returns(
                PaginatedResult<AuditLog>.Create(
                    [SampleEntries.Create()],
                    1,
                    20,
                    1));
        var handler = new GetEntityHistoryHandler(
            readService,
            actorDirectory,
            tenantContext);

        var result = await handler.Handle(
            new GetEntityHistoryQuery("User", "1", 1, 20));

        result.Items
            .Single()
            .Root
            .Changes
            .Single()
            .NewValue
            .ShouldBe("b");
        await readService.Received().SearchWithChangesAsync(
            new AuditLogFilter
            {
                TenantId = tenantId,
                RootEntityType = "User",
                RootEntityId = "1",
            },
            1,
            20,
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public void Validator_NeedsTheRecord()
    {
        var query = new GetEntityHistoryQuery(
            "User",
            "",
            1,
            20);

        new GetEntityHistoryValidator().Validate(query).IsValid.ShouldBeFalse();
    }
}
