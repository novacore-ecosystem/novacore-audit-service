using NovaCore.Audit.Application.Abstractions.Persistence.Cleanups;
using NovaCore.Audit.Application.Abstractions.Tenancy;
using NovaCore.Audit.Application.Features.Cleanups.Commands.CreateCleanupJob;
using NovaCore.Audit.Application.Features.Cleanups.Common;
using NovaCore.Audit.Application.Features.Cleanups.DTOs;
using NovaCore.Audit.Domain.Cleanups;
using NovaCore.BuildingBlock.Application.Abstractions.Services;
using NovaCore.BuildingBlock.Application.Exceptions;

namespace NovaCore.Audit.UnitTests.Application;

public sealed class CreateCleanupJobTests
{
    private static readonly DateTimeOffset _now = new(
        2026,
        1,
        31,
        12,
        0,
        0,
        TimeSpan.Zero);

    private readonly ICleanupJobWriteService _writeService = Substitute.For<ICleanupJobWriteService>();
    private readonly ICurrentUserService _currentUser = Substitute.For<ICurrentUserService>();
    private readonly ITenantContext _tenantContext = Substitute.For<ITenantContext>();

    [Fact]
    public async Task Handle_SchedulesAnEnabledJobAndDropsBlankFilters()
    {
        AuditCleanupJob? stored = null;
        await _writeService.AddAsync(
            Arg.Do<AuditCleanupJob>(x => stored = x),
            Arg.Any<CancellationToken>());
        var userId = Guid.NewGuid();
        _currentUser.GetUserId().Returns(userId);
        var rule = new CleanupJobRule
        {
            Name = " old ",
            RetentionDays = 90,
            Service = " ",
            Schedule = "0 3 * * *",
        };

        await HandleAsync(new CreateCleanupJobCommand(rule, true));

        stored!.Name.ShouldBe("old");
        stored.Service.ShouldBeNull();
        stored.CreatedBy.ShouldBe(userId.ToString());
        stored.NextRunAt.ShouldBe(
            new DateTime(
                2026,
                2,
                1,
                3,
                0,
                0,
                DateTimeKind.Utc));
    }

    [Fact]
    public async Task Handle_IsRefusedToATenant()
    {
        _tenantContext.TenantId.Returns(Guid.NewGuid());
        var rule = new CleanupJobRule
        {
            Name = "old",
            RetentionDays = 90,
        };

        await Should.ThrowAsync<ForbiddenException>(() => HandleAsync(
            new CreateCleanupJobCommand(rule, true)));
    }

    [Theory]
    [InlineData(29, null, false)]
    [InlineData(30, null, true)]
    [InlineData(30, "soon", false)]
    public void Validator_GuardsTheRetentionAndSchedule(
        int days,
        string? schedule,
        bool expected)
    {
        var rule = new CleanupJobRule
        {
            Name = "old",
            RetentionDays = days,
            Schedule = schedule,
        };
        var validator = new CreateCleanupJobValidator(new CleanupSettings());

        validator
            .Validate(new CreateCleanupJobCommand(rule, true))
            .IsValid
            .ShouldBe(expected);
    }

    /// <summary>
    /// Runs the command
    /// </summary>
    /// <param name="command">Command</param>
    /// <returns>The job id</returns>
    private Task<Guid> HandleAsync(CreateCleanupJobCommand command)
    {
        var clock = Substitute.For<TimeProvider>();
        clock.GetUtcNow().Returns(_now);
        var handler = new CreateCleanupJobHandler(
            _writeService,
            _currentUser,
            _tenantContext,
            clock);

        return handler.Handle(command);
    }
}
