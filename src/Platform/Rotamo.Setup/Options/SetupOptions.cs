using System.ComponentModel.DataAnnotations;

namespace Rotamo.Setup.Options;

/// <summary>Settings of the Setup run, bound from the <c>Setup</c> configuration section.</summary>
public sealed class SetupOptions
{
    /// <summary>The configuration section name.</summary>
    public const string SectionName = "Setup";

    /// <summary>The services present in the active AppHost profile. Only their migrations are applied.</summary>
    public IList<string> ActiveServices { get; init; } = [];

    /// <summary>The SQL login password of each service, by service name.</summary>
    [Required]
    public IDictionary<string, LoginOptions> Logins { get; init; } = new Dictionary<string, LoginOptions>();
}
