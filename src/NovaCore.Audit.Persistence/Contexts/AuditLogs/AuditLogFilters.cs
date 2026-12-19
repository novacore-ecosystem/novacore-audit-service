using NovaCore.Audit.Application.Features.AuditLogs.DTOs;

namespace NovaCore.Audit.Persistence.Contexts.AuditLogs;

public static class AuditLogFilters
{
    /// <summary>
    /// Turns a search filter into a query; an unset value does not narrow it
    /// </summary>
    /// <param name="filter">Search filter</param>
    /// <returns>The query</returns>
    public static FilterDefinition<AuditLog> From(AuditLogFilter filter)
    {
        var builder = Builders<AuditLog>.Filter;
        List<FilterDefinition<AuditLog>> conditions = [];

        if (filter.TenantId is not null) conditions.Add(
            builder.Eq(x => x.TenantId, filter.TenantId));
        if (filter.AppId is not null) conditions.Add(
            builder.Eq(x => x.AppId, filter.AppId));
        if (!string.IsNullOrEmpty(filter.Service)) conditions.Add(
            builder.Eq(x => x.Service, filter.Service));
        if (!string.IsNullOrEmpty(filter.RootEntityType)) conditions.Add(
            builder.Eq(x => x.RootEntityType, filter.RootEntityType));
        if (!string.IsNullOrEmpty(filter.RootEntityId)) conditions.Add(
            builder.Eq(x => x.RootEntityId, filter.RootEntityId));
        if (filter.Action is not null) conditions.Add(
            builder.Eq(x => x.RootAction, filter.Action.Value));
        if (!string.IsNullOrEmpty(filter.Actor)) conditions.Add(
            builder.Eq(x => x.Actor, filter.Actor));
        if (!string.IsNullOrEmpty(filter.CorrelationId)) conditions.Add(
            builder.Eq(x => x.CorrelationId, filter.CorrelationId));
        if (filter.From is not null) conditions.Add(
            builder.Gte(x => x.OccurredAt, filter.From.Value));
        if (filter.To is not null) conditions.Add(
            builder.Lte(x => x.OccurredAt, filter.To.Value));

        return conditions.Count == 0
            ? builder.Empty
            : builder.And(conditions);
    }
}
