using NovaCore.Audit.Application.Abstractions.Persistence.AuditLogs;
using NovaCore.Audit.Application.Abstractions.Tenancy;
using NovaCore.Audit.Application.Features.AuditLogs.DTOs;
using NovaCore.Audit.Application.Features.AuditLogs.Queries.GetAuditLogFacets;
using NovaCore.Audit.Application.Features.AuditLogs.Queries.GetAuditLogStatistics;
using NovaCore.Audit.Application.Features.AuditLogs.Queries.GetAuditStorage;
using NovaCore.BuildingBlock.Application.Exceptions;

namespace NovaCore.Audit.UnitTests.Application;

public sealed class AuditDashboardTests
{
    private static readonly DateTimeOffset _now = new(
        2026,
        1,
        31,
        0,
        0,
        0,
        TimeSpan.Zero);

    private readonly IAuditLogReadService _readService = Substitute.For<IAuditLogReadService>();
    private readonly ITenantContext _tenantContext = Substitute.For<ITenantContext>();

    [Fact]
    public async Task Facets_AreReadForTheTenantOfTheCaller()
    {
        var tenantId = Guid.NewGuid();
        _tenantContext.TenantId.Returns(tenantId);

        await new GetAuditLogFacetsHandler(
            _readService,
            _tenantContext).Handle(new GetAuditLogFacetsQuery());

        await _readService
            .Received()
            .GetFacetsAsync(tenantId, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Statistics_LookAtTheLastThirtyDaysByDefault()
    {
        var clock = Substitute.For<TimeProvider>();
        clock.GetUtcNow().Returns(_now);
        var handler = new GetAuditLogStatisticsHandler(
            _readService,
            _tenantContext,
            clock);

        await handler.Handle(
            new GetAuditLogStatisticsQuery(new AuditLogFilter()));

        await _readService.Received().GetStatisticsAsync(
            new AuditLogFilter
            {
                From = _now.UtcDateTime.AddDays(-30),
            },
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Storage_IsRefusedToATenant()
    {
        _tenantContext.TenantId.Returns(Guid.NewGuid());
        var handler = new GetAuditStorageHandler(_readService, _tenantContext);

        await Should.ThrowAsync<ForbiddenException>(() => handler.Handle(
            new GetAuditStorageQuery()));
        await _readService
            .DidNotReceive()
            .GetStorageAsync(Arg.Any<CancellationToken>());
    }
}
