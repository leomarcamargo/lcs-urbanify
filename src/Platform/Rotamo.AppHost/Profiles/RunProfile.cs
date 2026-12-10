using Rotamo.AppHost.Enums;

namespace Rotamo.AppHost.Profiles;

/// <summary>A resolved run profile: everything the AppHost has to start.</summary>
/// <param name="Name">The profile name.</param>
/// <param name="Services">The services to start, each one after the services it calls.</param>
/// <param name="Resources">The infrastructure to start besides SQL Server and RabbitMQ.</param>
internal sealed record RunProfile(
    string Name,
    IReadOnlyList<string> Services,
    IReadOnlySet<AppHostResource> Resources)
{
    public bool Runs(string service) => Services.Contains(service);

    public bool Includes(AppHostResource resource) => Resources.Contains(resource);
}
