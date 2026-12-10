using Rotamo.AppHost.Enums;

namespace Rotamo.AppHost.Profiles;

/// <summary>A run profile as declared, before its dependencies are resolved.</summary>
/// <param name="Services">The services the profile is about.</param>
/// <param name="AdditionalResources">
/// Infrastructure the profile starts to work on its own service, which services calling that one do not need.
/// </param>
internal sealed record ProfileDefinition(
    IReadOnlyList<string> Services,
    IReadOnlyList<AppHostResource> AdditionalResources);
