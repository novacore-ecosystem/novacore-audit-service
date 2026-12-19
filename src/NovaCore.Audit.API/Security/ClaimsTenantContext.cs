using NovaCore.BuildingBlock.Application.Exceptions;
using NovaCore.BuildingBlock.SharedKernel.Constants;

using NovaCore.Audit.Application.Abstractions.Tenancy;

namespace NovaCore.Audit.API.Security;

/// <summary>
/// Takes the tenant of the caller from the access token; a token without one is a platform operator
/// </summary>
public sealed class ClaimsTenantContext(
    IHttpContextAccessor httpContextAccessor) : ITenantContext
{
    public Guid? TenantId => Read(
        httpContextAccessor.HttpContext?.User.FindFirst(
            AppClaimTypes.TenantId)?.Value);

    /// <summary>
    /// Reads the claim; an unreadable one must not widen what the caller sees
    /// </summary>
    /// <param name="claim">Claim value</param>
    /// <returns>The tenant, or null when the token has none</returns>
    private static Guid? Read(string? claim)
    {
        if (claim is null) return null;

        return Guid.TryParse(claim, out var tenantId)
            ? tenantId
            : throw new ForbiddenException("The tenant of the access token cannot be read.");
    }
}
