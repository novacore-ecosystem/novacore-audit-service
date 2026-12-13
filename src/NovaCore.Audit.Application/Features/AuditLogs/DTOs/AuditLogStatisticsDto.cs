namespace NovaCore.Audit.Application.Features.AuditLogs.DTOs;

public sealed record AuditLogStatisticsDto(
    long Total,
    IReadOnlyList<CountDto> ByAction,
    IReadOnlyList<CountDto> ByService,
    IReadOnlyList<CountDto> ByRootEntityType,
    IReadOnlyList<DayCountDto> ByDay);
