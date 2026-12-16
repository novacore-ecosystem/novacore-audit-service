using MongoDB.Bson;

using NovaCore.Audit.Domain.Cleanups;
using NovaCore.Audit.Domain.Cleanups.Enums;
using NovaCore.BuildingBlock.Mongo;

namespace NovaCore.Audit.UnitTests.Domain;

public sealed class CleanupTests
{
    private static readonly DateTime _now = new(
        2026,
        1,
        31,
        0,
        0,
        0,
        DateTimeKind.Utc);

    [Fact]
    public void CutoffAt_GoesBackTheRetention()
    {
        var job = new AuditCleanupJob
        {
            Name = "old",
            RetentionDays = 30,
        };

        job.CutoffAt(_now).ShouldBe(_now.AddDays(-30));
    }

    [Theory]
    [InlineData(true, -1, null, true)]
    [InlineData(true, 1, null, false)]
    [InlineData(false, -1, null, false)]
    [InlineData(false, 1, "operator", true)]
    public void IsDue_FollowsTheScheduleAndRequests(
        bool enabled,
        int nextRunMinutes,
        string? requestedBy,
        bool expected)
    {
        var job = new AuditCleanupJob
        {
            Name = "old",
            Enabled = enabled,
            NextRunAt = _now.AddMinutes(nextRunMinutes),
            RunRequestedBy = requestedBy,
        };

        job.IsDue(_now).ShouldBe(expected);
    }

    [Fact]
    public void IsDue_IsFalseForAJobWithoutSchedule()
    {
        var job = new AuditCleanupJob
        {
            Name = "old",
            Enabled = true,
        };

        job.IsDue(_now).ShouldBeFalse();
    }

    [Fact]
    public void Documents_KeepTheirStoredFieldNames()
    {
        MongoDocumentConventions.Register();
        var job = new AuditCleanupJob
        {
            Id = Guid.NewGuid(),
            Name = "old",
            RetentionDays = 30,
            Service = "account-service",
            TenantId = Guid.NewGuid(),
            RootEntityType = "User",
            Schedule = "0 3 * * *",
            NextRunAt = _now,
            RunRequestedBy = "a",
            LastRunAt = _now,
            CreatedBy = "a",
            UpdatedBy = "a",
        };
        var run = new AuditCleanupRun
        {
            Id = Guid.NewGuid(),
            JobId = job.Id,
            JobName = job.Name,
            Trigger = CleanupTrigger.Manual,
            RequestedBy = "a",
            Cutoff = _now,
            Error = "e",
            FinishedAt = _now,
        };

        var storedJob = job.ToBsonDocument();
        var storedRun = run.ToBsonDocument();

        storedJob.Names.ShouldBe(
            [
                "_id",
                "created_at",
                "updated_at",
                "name",
                "retention_days",
                "service",
                "tenant_id",
                "root_entity_type",
                "schedule",
                "enabled",
                "next_run_at",
                "run_requested_by",
                "last_run_at",
                "created_by",
                "updated_by",
            ],
            ignoreOrder: true);
        storedRun.Names.ShouldBe(
            [
                "_id",
                "created_at",
                "updated_at",
                "job_id",
                "job_name",
                "trigger",
                "requested_by",
                "cutoff",
                "deleted_count",
                "status",
                "error",
                "finished_at",
            ],
            ignoreOrder: true);
        storedRun["status"].AsString.ShouldBe("Running");
    }
}
