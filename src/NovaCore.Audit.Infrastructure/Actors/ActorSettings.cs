namespace NovaCore.Audit.Infrastructure.Actors;

public sealed class ActorSettings
{
    /// <summary>Configuration section name.</summary>
    public const string Section = "Actors";

    /// <summary>Whether actor names are looked up.</summary>
    public bool Enabled { get; set; }
    /// <summary>Address of the gRPC user service.</summary>
    public string Address { get; set; } = string.Empty;
    /// <summary>Key the user service accepts callers with.</summary>
    public string ServiceKey { get; set; } = string.Empty;
}
