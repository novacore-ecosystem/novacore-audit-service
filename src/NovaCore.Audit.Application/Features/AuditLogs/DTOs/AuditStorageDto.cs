namespace NovaCore.Audit.Application.Features.AuditLogs.DTOs;

public sealed record AuditStorageDto(
    long EntryCount,
    long DataSizeBytes,
    long StorageSizeBytes,
    long IndexSizeBytes,
    DateTime? OldestEntryAt,
    DateTime? NewestEntryAt);
