namespace NovaCore.Audit.Application.Features.AuditLogs.DTOs;

public sealed record DayCountDto(
    DateOnly Day,
    long Count);
