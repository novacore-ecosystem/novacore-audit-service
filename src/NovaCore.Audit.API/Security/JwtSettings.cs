namespace NovaCore.Audit.API.Security;

public sealed class JwtSettings
{
    /// <summary>Configuration section name.</summary>
    public const string Section = "Jwt";

    /// <summary>Key tokens are signed with.</summary>
    public string SecretKey { get; set; } = string.Empty;
    /// <summary>Who issues the tokens.</summary>
    public string Issuer { get; set; } = string.Empty;
    /// <summary>Who the tokens are for.</summary>
    public string Audience { get; set; } = string.Empty;
}
