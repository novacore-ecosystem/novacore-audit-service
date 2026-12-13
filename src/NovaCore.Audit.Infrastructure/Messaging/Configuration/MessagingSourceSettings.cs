namespace NovaCore.Audit.Infrastructure.Messaging.Configuration;

public sealed class MessagingSourceSettings
{
    /// <summary>Configuration section name.</summary>
    public const string Section = "Messaging";

    /// <summary>Topic prefixes of the services whose changes are recorded.</summary>
    public string[] Sources { get; set; } = [];
}
