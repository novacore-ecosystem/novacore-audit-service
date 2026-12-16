using NovaCore.Audit.Application.Abstractions.Persistence.AuditLogs;
using NovaCore.Audit.Application.Abstractions.Services;
using NovaCore.Audit.Application.Abstractions.Tenancy;
using NovaCore.Audit.Application.Features.AuditLogs.Queries.GetAuditLog;
using NovaCore.Audit.Domain.AuditLogs;
using NovaCore.BuildingBlock.Application.Exceptions;

namespace NovaCore.Audit.UnitTests.Application;

public sealed class GetAuditLogTests
{
    private readonly IAuditLogReadService _readService = Substitute.For<IAuditLogReadService>();
    private readonly IActorDirectory _actorDirectory = Substitute.For<IActorDirectory>();
    private readonly ITenantContext _tenantContext = Substitute.For<ITenantContext>();

    [Fact]
    public async Task Handle_ReturnsTheTreeWithTheActorName()
    {
        var entry = SampleEntries.Create(actor: "a");
        _readService
            .FindAsync(
                entry.Id,
                null,
                Arg.Any<CancellationToken>())
            .Returns(entry);
        _actorDirectory
            .GetNamesAsync(
                Arg.Any<IReadOnlyCollection<string>>(),
                Arg.Any<CancellationToken>())
            .Returns(new Dictionary<string, string>
            {
                ["a"] = "Ann",
            });

        var result = await HandleAsync(entry.Id);

        result.ActorName.ShouldBe("Ann");
        result.Root.Changes.Single().PropertyName.ShouldBe("Name");
    }

    [Fact]
    public async Task Handle_HidesEntriesOfOtherTenants()
    {
        var tenantId = Guid.NewGuid();
        var id = Guid.NewGuid();
        _tenantContext.TenantId.Returns(tenantId);
        _readService
            .FindAsync(
                id,
                tenantId,
                Arg.Any<CancellationToken>())
            .Returns((AuditLog?)null);

        await Should.ThrowAsync<NotFoundException>(() => HandleAsync(id));
        await _readService
            .Received()
            .FindAsync(
                id,
                tenantId,
                Arg.Any<CancellationToken>());
    }

    /// <summary>
    /// Runs the query
    /// </summary>
    /// <param name="id">Entry id</param>
    /// <returns>The entry</returns>
    private Task<NovaCore.Audit.Application.Features.AuditLogs.DTOs.AuditLogDto> HandleAsync(
        Guid id)
    {
        var handler = new GetAuditLogHandler(
            _readService,
            _actorDirectory,
            _tenantContext);

        return handler.Handle(new GetAuditLogQuery(id));
    }
}
