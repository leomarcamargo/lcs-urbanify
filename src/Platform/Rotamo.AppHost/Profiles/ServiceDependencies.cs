using Rotamo.AppHost.Enums;

namespace Rotamo.AppHost.Profiles;

/// <summary>What one service needs in order to run.</summary>
/// <param name="Resources">The infrastructure the service uses.</param>
/// <param name="Calls">The services it calls synchronously. Services that only consume its events are not listed.</param>
internal sealed record ServiceDependencies(
    IReadOnlyList<AppHostResource> Resources,
    IReadOnlyList<string> Calls);
