using Aspire.Hosting.Docker;
using Aspire.Hosting.Docker.Resources;

namespace Rotamo.AppHost.Extensions;

/// <summary>The Compose environment that <c>aspire publish</c> generates <c>deploy/compose</c> from.</summary>
internal static class ComposeEnvironmentExtensions
{
    private const string EnvironmentName = "compose";
    private const string ProjectName = "rotamo";
    private const string DashboardServiceName = $"{EnvironmentName}-dashboard";

    /// <summary>Adds the Compose environment. It has no effect on <c>aspire run</c>.</summary>
    /// <param name="builder">The AppHost builder.</param>
    /// <returns>The environment resource builder.</returns>
    public static IResourceBuilder<DockerComposeEnvironmentResource> AddRotamoComposeEnvironment(
        this IDistributedApplicationBuilder builder)
    {
        return builder.AddDockerComposeEnvironment(EnvironmentName)
            // The default dashboard image is a nightly build.
            .WithDashboard(dashboard => dashboard
                .WithImageRegistry("mcr.microsoft.com")
                .WithImage("aspire/dashboard")
                .WithImageTag("17.0.1"))
            .ConfigureComposeFile(file =>
            {
                file.Name = ProjectName;
                file.Services[DashboardServiceName].Ports = ["127.0.0.1:18888:18888"];
                WaitForHealthyDependencies(file);
            });
    }

    // The publisher turns WaitFor into "service_started". A dependency with a healthcheck has to be healthy, as in
    // aspire run. "service_completed_successfully" (WaitForCompletion) stays as it is.
    private static void WaitForHealthyDependencies(ComposeFile file)
    {
        foreach (var service in file.Services.Values)
        {
            foreach (var (name, dependency) in service.DependsOn)
            {
                if (dependency.Condition == "service_started" && file.Services[name].Healthcheck is not null)
                {
                    dependency.Condition = "service_healthy";
                }
            }
        }
    }
}
