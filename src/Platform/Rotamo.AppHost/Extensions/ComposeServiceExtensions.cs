using Aspire.Hosting.Docker.Resources.ComposeNodes;
using Aspire.Hosting.Docker.Resources.ServiceNodes;

namespace Rotamo.AppHost.Extensions;

/// <summary>What the Compose publisher does not derive from the resource model.</summary>
internal static class ComposeServiceExtensions
{
    /// <summary>
    /// Sets the healthcheck and the host ports of the resource in the generated Compose file. Ports are bound to the
    /// loopback address only, as in <c>aspire run</c>, because the development credentials are public.
    /// </summary>
    /// <typeparam name="TResource">The resource type.</typeparam>
    /// <param name="resource">The resource builder.</param>
    /// <param name="healthcheck">The container healthcheck.</param>
    /// <param name="ports">The published ports, each one as <c>host:container</c>.</param>
    /// <param name="configure">Further changes to the Compose service.</param>
    /// <returns>The same builder, for chaining.</returns>
    public static IResourceBuilder<TResource> PublishToCompose<TResource>(
        this IResourceBuilder<TResource> resource,
        Healthcheck healthcheck,
        IReadOnlyList<string> ports,
        Action<Service>? configure = null)
        where TResource : IComputeResource
    {
        return resource.PublishAsDockerComposeService((_, service) =>
        {
            service.Healthcheck = healthcheck;
            service.Ports = [.. ports.Select(port => $"127.0.0.1:{port}")];
            configure?.Invoke(service);
        });
    }
}
