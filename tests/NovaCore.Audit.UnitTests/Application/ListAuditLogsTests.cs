using NovaCore.Audit.Application.Abstractions.Persistence.AuditLogs;
using NovaCore.Audit.Application.Abstractions.Services;
using NovaCore.Audit.Application.Abstractions.Tenancy;
using NovaCore.Audit.Application.Features.AuditLogs.DTOs;
using NovaCore.Audit.Application.Features.AuditLogs.Queries.ListAuditLogs;
using NovaCore.BuildingBlock.Application.Abstractions.Common;

namespace NovaCore.Audit.UnitTests.Application;

public sealed class ListAuditLogsTests
{
    private readonly IAuditLogReadService _readService = Substitute.For<IAuditLogReadService>();
    private readonly IActorDirectory _actorDirectory = Substitute.For<IActorDirectory>();
    private readonly ITenantContext _tenantContext = Substitute.For<ITenantContext>();

    [Fact]
    public async Task Handle_ReadsOnlyTheTenantOfTheCaller()
    {
        var tenantId = Guid.NewGuid();
        _tenantContext.TenantId.Returns(tenantId);
        GivenPage([]);

        await HandleAsync(new AuditLogFilter
        {
            TenantId = Guid.NewGuid(),
        });

        await _readService.Received().SearchAsync(
            Arg.Is<AuditLogFilter>(x => x!.TenantId == tenantId),
            1,
            20,
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_KeepsTheRequestedTenantForAnOperator()
    {
        var tenantId = Guid.NewGuid();
        GivenPage([]);

        await HandleAsync(new AuditLogFilter
        {
            TenantId = tenantId,
        });

        await _readService.Received().SearchAsync(
            Arg.Is<AuditLogFilter>(x => x!.TenantId == tenantId),
            1,
            20,
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_AddsActorNames()
    {
        GivenPage([Item("a"), Item("b"), Item(null)]);
        _actorDirectory
            .GetNamesAsync(
                Arg.Any<IReadOnlyCollection<string>>(),
                Arg.Any<CancellationToken>())
            .Returns(new Dictionary<string, string>
            {
                ["a"] = "Ann",
            });

        var result = await HandleAsync(new AuditLogFilter());

        result.Items.Select(x => x.ActorName).ShouldBe(["Ann", null, null]);
    }

    /// <summary>
    /// Sets the page the store returns
    /// </summary>
    /// <param name="items">Entries</param>
    private void GivenPage(AuditLogListItemDto[] items)
    {
        _actorDirectory
            .GetNamesAsync(
                Arg.Any<IReadOnlyCollection<string>>(),
                Arg.Any<CancellationToken>())
            .Returns(new Dictionary<string, string>());
        _readService
            .SearchAsync(
                Arg.Any<AuditLogFilter>(),
                Arg.Any<int>(),
                Arg.Any<int>(),
                Arg.Any<CancellationToken>())
            .Returns(
                PaginatedResult<AuditLogListItemDto>.Create(
                    items,
                    1,
                    20,
                    items.Length));
    }

    /// <summary>
    /// Runs the query
    /// </summary>
    /// <param name="filter">Filter</param>
    /// <returns>The page</returns>
    private Task<PaginatedResult<AuditLogListItemDto>> HandleAsync(
        AuditLogFilter filter)
    {
        var handler = new ListAuditLogsHandler(
            _readService,
            _actorDirectory,
            _tenantContext);

        return handler.Handle(new ListAuditLogsQuery(
            filter,
            1,
            20));
    }

    /// <summary>
    /// Builds a list entry
    /// </summary>
    /// <param name="actor">Actor id</param>
    /// <returns>The entry</returns>
    private static AuditLogListItemDto Item(string? actor)
        => new()
        {
            RootEntityType = "User",
            RootEntityId = "1",
            Actor = actor,
        };
}
