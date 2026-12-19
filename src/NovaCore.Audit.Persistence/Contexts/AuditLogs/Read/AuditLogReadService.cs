using MongoDB.Bson;

using NovaCore.Audit.Application.Abstractions.Persistence.AuditLogs;
using NovaCore.Audit.Application.Features.AuditLogs.DTOs;

namespace NovaCore.Audit.Persistence.Contexts.AuditLogs.Read;

public sealed class AuditLogReadService(
    AuditMongoContext context) : IAuditLogReadService
{
    private const int _topRecordTypes = 20;

    public async Task<PaginatedResult<AuditLogListItemDto>> SearchAsync(
        AuditLogFilter filter,
        int page,
        int pageSize,
        CancellationToken ct = default)
    {
        var query = AuditLogFilters.From(filter);
        var items = await ListQuery(query)
            .Page(page, pageSize)
            .ToListAsync(ct);
        var total = await context.AuditLogs.CountForPagingAsync(query, ct);

        return PaginatedResult<AuditLogListItemDto>.Create(
            items,
            page,
            pageSize,
            total);
    }

    public async Task<PaginatedResult<AuditLog>> SearchWithChangesAsync(
        AuditLogFilter filter,
        int page,
        int pageSize,
        CancellationToken ct = default)
    {
        var query = AuditLogFilters.From(filter);
        var items = await context.AuditLogs
            .Find(query)
            .SortByDescending(x => x.OccurredAt)
            .Page(page, pageSize)
            .ToListAsync(ct);
        var total = await context.AuditLogs.CountForPagingAsync(query, ct);

        return PaginatedResult<AuditLog>.Create(
            items,
            page,
            pageSize,
            total);
    }

    public async Task<AuditLog?> FindAsync(
        Guid id,
        Guid? tenantId,
        CancellationToken ct = default)
    {
        var builder = Builders<AuditLog>.Filter;
        var query = builder.Eq(x => x.Id, id);
        if (tenantId is not null)
            query &= builder.Eq(x => x.TenantId, tenantId);

        return await context.AuditLogs
            .Find(query)
            .FirstOrDefaultAsync(ct);
    }

    public async Task<AuditLogFacetsDto> GetFacetsAsync(
        Guid? tenantId,
        CancellationToken ct = default)
    {
        var filter = new AuditLogFilter
        {
            TenantId = tenantId,
        };
        var query = AuditLogFilters.From(filter);

        var services = await DistinctAsync(
            x => x.Service!,
            query,
            ct);
        var rootEntityTypes = await DistinctAsync(
            x => x.RootEntityType,
            query,
            ct);

        return new AuditLogFacetsDto(services, rootEntityTypes);
    }

    public async Task<AuditLogStatisticsDto> GetStatisticsAsync(
        AuditLogFilter filter,
        CancellationToken ct = default)
    {
        var query = AuditLogFilters.From(filter);

        var total = await context.AuditLogs.CountDocumentsAsync(
            query,
            cancellationToken: ct);
        var byAction = await ByActionQuery(query).ToListAsync(ct);
        var byService = await ByServiceQuery(query).ToListAsync(ct);
        var byType = await ByRecordTypeQuery(query).ToListAsync(ct);
        var byDay = await ByDayQuery(query).ToListAsync(ct);

        var actions = byAction
            .Select(x => new CountDto(x.Key.ToString(), x.Count))
            .ToArray();
        var services = byService
            .Select(x => new CountDto(x.Key ?? string.Empty, x.Count))
            .ToArray();
        var types = byType
            .Select(x => new CountDto(x.Key, x.Count))
            .ToArray();
        var days = byDay
            .Select(x => new DayCountDto(DateOnly.FromDateTime(x.Key), x.Count))
            .OrderBy(x => x.Day)
            .ToArray();

        return new AuditLogStatisticsDto(
            total,
            actions,
            services,
            types,
            days);
    }

    public async Task<AuditStorageDto> GetStorageAsync(
        CancellationToken ct = default)
    {
        var stages = new[] { new BsonDocument(
            "$collStats",
            new BsonDocument("storageStats", new BsonDocument())) };
        var pipeline = PipelineDefinition<AuditLog, BsonDocument>.Create(stages);
        var shards = await context.AuditLogs
            .Aggregate(pipeline, cancellationToken: ct)
            .ToListAsync(ct);
        var statistics = shards
            .Select(x => x["storageStats"].AsBsonDocument)
            .ToArray();

        var oldest = await context.AuditLogs
            .Find(FilterDefinition<AuditLog>.Empty)
            .SortBy(x => x.OccurredAt)
            .Project(x => (DateTime?)x.OccurredAt)
            .FirstOrDefaultAsync(ct);
        var newest = await context.AuditLogs
            .Find(FilterDefinition<AuditLog>.Empty)
            .SortByDescending(x => x.OccurredAt)
            .Project(x => (DateTime?)x.OccurredAt)
            .FirstOrDefaultAsync(ct);

        return new AuditStorageDto(
            Sum(statistics, "count"),
            Sum(statistics, "size"),
            Sum(statistics, "storageSize"),
            Sum(statistics, "totalIndexSize"),
            oldest,
            newest);
    }

    /// <summary>
    /// Builds the list query, which leaves the change trees in the database
    /// </summary>
    /// <param name="query">Filter</param>
    /// <returns>The query, newest first</returns>
    internal IFindFluent<AuditLog, AuditLogListItemDto> ListQuery(
        FilterDefinition<AuditLog> query)
        => context.AuditLogs
            .Find(query)
            .SortByDescending(x => x.OccurredAt)
            .Project(x => new AuditLogListItemDto
            {
                Id = x.Id,
                TenantId = x.TenantId,
                AppId = x.AppId,
                Service = x.Service,
                RootEntityType = x.RootEntityType,
                RootEntityId = x.RootEntityId,
                RootAction = x.RootAction,
                Actor = x.Actor,
                CorrelationId = x.CorrelationId,
                BusinessAction = x.Metadata!.BusinessAction,
                OccurredAt = x.OccurredAt,
            });

    /// <summary>
    /// Builds the count per action
    /// </summary>
    /// <param name="query">Filter</param>
    /// <returns>The query</returns>
    internal IAggregateFluent<Bucket<AuditAction>> ByActionQuery(
        FilterDefinition<AuditLog> query)
        => context.AuditLogs
            .Aggregate()
            .Match(query)
            .Group(
                x => x.RootAction,
                x => new Bucket<AuditAction>
                {
                    Key = x.Key,
                    Count = x.LongCount(),
                });

    /// <summary>
    /// Builds the count per service
    /// </summary>
    /// <param name="query">Filter</param>
    /// <returns>The query</returns>
    internal IAggregateFluent<Bucket<string?>> ByServiceQuery(
        FilterDefinition<AuditLog> query)
        => context.AuditLogs
            .Aggregate()
            .Match(query)
            .Group(
                x => x.Service,
                x => new Bucket<string?>
                {
                    Key = x.Key,
                    Count = x.LongCount(),
                });

    /// <summary>
    /// Builds the count of the most changed record types
    /// </summary>
    /// <param name="query">Filter</param>
    /// <returns>The query</returns>
    internal IAggregateFluent<Bucket<string>> ByRecordTypeQuery(
        FilterDefinition<AuditLog> query)
        => context.AuditLogs
            .Aggregate()
            .Match(query)
            .Group(
                x => x.RootEntityType,
                x => new Bucket<string>
                {
                    Key = x.Key,
                    Count = x.LongCount(),
                })
            .SortByDescending(x => x.Count)
            .Limit(_topRecordTypes);

    /// <summary>
    /// Builds the count per day
    /// </summary>
    /// <param name="query">Filter</param>
    /// <returns>The query</returns>
    internal IAggregateFluent<Bucket<DateTime>> ByDayQuery(
        FilterDefinition<AuditLog> query)
        => context.AuditLogs
            .Aggregate()
            .Match(query)
            .Group(
                x => x.OccurredAt.Date,
                x => new Bucket<DateTime>
                {
                    Key = x.Key,
                    Count = x.LongCount(),
                });

    /// <summary>
    /// Lists the values a field takes, without empty ones
    /// </summary>
    /// <param name="field">Field</param>
    /// <param name="query">Filter</param>
    /// <returns>A collection of values in order</returns>
    private async Task<IReadOnlyList<string>> DistinctAsync(
        System.Linq.Expressions.Expression<Func<AuditLog, string>> field,
        FilterDefinition<AuditLog> query,
        CancellationToken ct)
    {
        var cursor = await context.AuditLogs.DistinctAsync(
            field,
            query,
            cancellationToken: ct);
        var values = await cursor.ToListAsync(ct);

        return [.. values.Where(x => !string.IsNullOrEmpty(x)).Order()];
    }

    /// <summary>
    /// Adds up one number over the shards
    /// </summary>
    /// <param name="statistics">Storage statistics</param>
    /// <param name="name">Field name</param>
    /// <returns>The total</returns>
    private static long Sum(
        IEnumerable<BsonDocument> statistics,
        string name)
        => statistics.Sum(x => x.GetValue(name, 0).ToInt64());

    /// <summary>
    /// One group of a count
    /// </summary>
    internal sealed class Bucket<TKey>
    {
        /// <summary>Value the group shares</summary>
        public TKey Key { get; set; } = default!;
        /// <summary>Entries in the group</summary>
        public long Count { get; set; }
    }
}
