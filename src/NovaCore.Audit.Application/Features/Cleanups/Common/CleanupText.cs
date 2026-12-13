namespace NovaCore.Audit.Application.Features.Cleanups.Common;

public static class CleanupText
{
    /// <summary>
    /// Trims a filter; a blank one means no filter.
    /// </summary>
    /// <param name="value">Text of the filter</param>
    /// <returns>The trimmed text, or null</returns>
    public static string? Optional(string? value)
        => string.IsNullOrWhiteSpace(value)
            ? null
            : value.Trim();
}
