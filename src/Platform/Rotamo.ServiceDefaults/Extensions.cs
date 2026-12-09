using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Http.Resilience;
using Microsoft.Extensions.Logging;
using OpenTelemetry;
using OpenTelemetry.Metrics;
using OpenTelemetry.Trace;

namespace Rotamo.ServiceDefaults;

/// <summary>
/// Defaults shared by every Rotamo service: OpenTelemetry, health checks, service discovery and HTTP resilience.
/// Each API and worker calls <c>AddServiceDefaults</c> on its builder, and each web application also calls
/// <see cref="MapDefaultEndpoints(WebApplication)"/>.
/// </summary>
public static class Extensions
{
    private const string LivenessTag = "live";
    private const string HealthPath = "/health";
    private const string AlivePath = "/alive";

    extension(IHostApplicationBuilder builder)
    {
        /// <summary>
        /// Adds OpenTelemetry, the default health checks, service discovery, lifetime validation and the standard
        /// resilience handler for every <see cref="System.Net.Http.HttpClient"/>.
        /// </summary>
        /// <returns>The same builder, for chaining.</returns>
        public IHostApplicationBuilder AddServiceDefaults()
        {
            builder.ConfigureOpenTelemetry();

            builder.AddDefaultHealthChecks();

            builder.Services.AddServiceDiscovery();

            builder.ValidateServiceLifetimes();

            builder.Services.ConfigureHttpClientDefaults(http =>
            {
                // A request that is not idempotent (POST, PUT, PATCH, DELETE) is never retried: the server may have
                // handled the first attempt, and an upload stream cannot be sent twice.
                http.AddStandardResilienceHandler(options =>
                {
                    options.Retry.DisableForUnsafeHttpMethods();
                    options.AttemptTimeout.Timeout = TimeSpan.FromSeconds(30);
                    options.TotalRequestTimeout.Timeout = TimeSpan.FromSeconds(90);

                    // Must be at least twice the attempt timeout.
                    options.CircuitBreaker.SamplingDuration = TimeSpan.FromSeconds(60);
                });

                http.AddServiceDiscovery();
            });

            return builder;
        }

        /// <summary>
        /// Checks the lifetimes of the registered services in every environment, not only in Development: the
        /// application does not start when a singleton depends on a scoped service (a captive dependency) or a
        /// service cannot be built.
        /// </summary>
        /// <returns>The same builder, for chaining.</returns>
        public IHostApplicationBuilder ValidateServiceLifetimes()
        {
            builder.ConfigureContainer(new DefaultServiceProviderFactory(new ServiceProviderOptions
            {
                ValidateScopes = true,
                ValidateOnBuild = true,
            }));

            return builder;
        }

        /// <summary>
        /// Collects logs, metrics and traces, and exports them over OTLP when <c>OTEL_EXPORTER_OTLP_ENDPOINT</c> is set
        /// (Aspire sets it for every resource it starts).
        /// </summary>
        /// <returns>The same builder, for chaining.</returns>
        public IHostApplicationBuilder ConfigureOpenTelemetry()
        {
            builder.Logging.AddOpenTelemetry(logging =>
            {
                logging.IncludeFormattedMessage = true;
                logging.IncludeScopes = true;
            });

            builder.Services.AddOpenTelemetry()
                .WithMetrics(metrics => metrics
                    .AddAspNetCoreInstrumentation()
                    .AddHttpClientInstrumentation()
                    .AddRuntimeInstrumentation())
                // Health probes run every few seconds and would drown the real requests, so they are not traced.
                .WithTracing(tracing => tracing
                    .AddSource(builder.Environment.ApplicationName)
                    .AddAspNetCoreInstrumentation(aspNetCore => aspNetCore.Filter = context => !IsHealthEndpoint(context.Request.Path))
                    .AddHttpClientInstrumentation());

            if (!string.IsNullOrWhiteSpace(builder.Configuration["OTEL_EXPORTER_OTLP_ENDPOINT"]))
            {
                builder.Services.AddOpenTelemetry().UseOtlpExporter();
            }

            return builder;
        }

        /// <summary>
        /// Adds the <c>self</c> liveness check. Integrations (SQL Server, Redis, RabbitMQ...) add their own readiness
        /// checks when they are registered.
        /// </summary>
        /// <returns>The same builder, for chaining.</returns>
        public IHostApplicationBuilder AddDefaultHealthChecks()
        {
            builder.Services.AddHealthChecks()
                .AddCheck("self", () => HealthCheckResult.Healthy(), [LivenessTag]);

            return builder;
        }
    }

    /// <summary>
    /// Maps <c>/health</c> (readiness: every check must pass) and <c>/alive</c> (liveness: only checks tagged
    /// <c>live</c>). They are mapped in every environment so an orchestrator can probe the application; the responses
    /// carry only the overall status, never the details of a check.
    /// </summary>
    /// <param name="app">The web application.</param>
    /// <returns>The same application, for chaining.</returns>
    public static WebApplication MapDefaultEndpoints(this WebApplication app)
    {
        ArgumentNullException.ThrowIfNull(app);

        app.MapHealthChecks(HealthPath);

        app.MapHealthChecks(AlivePath, new HealthCheckOptions
        {
            Predicate = registration => registration.Tags.Contains(LivenessTag),
        });

        return app;
    }

    private static bool IsHealthEndpoint(PathString path) =>
        path.StartsWithSegments(HealthPath, StringComparison.OrdinalIgnoreCase)
        || path.StartsWithSegments(AlivePath, StringComparison.OrdinalIgnoreCase);
}
