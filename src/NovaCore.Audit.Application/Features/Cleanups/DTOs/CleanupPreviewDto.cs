namespace NovaCore.Audit.Application.Features.Cleanups.DTOs;

public sealed record CleanupPreviewDto(
    DateTime Cutoff,
    long MatchingCount,
    DateTime? OldestEntryAt);
