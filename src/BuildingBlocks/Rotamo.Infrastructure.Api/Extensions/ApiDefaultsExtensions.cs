using System.Text.Json.Serialization;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using Rotamo.Infrastructure.Api.ErrorHandling;

namespace Rotamo.Infrastructure.Api.Extensions;

/// <summary>Registration of what every Rotamo HTTP API does the same way.</summary>
public static class ApiDefaultsExtensions
{
    /// <summary>
    /// Adds ProblemDetails, the mapping of the expected exceptions to status codes, enums written by name and
    /// validation messages in English. The application must still call <c>UseExceptionHandler</c>.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The same service collection, for chaining.</returns>
    public static IServiceCollection AddApiDefaults(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);

        // The API speaks English, whatever the culture of the machine that runs it.
        ValidatorOptions.Global.LanguageManager.Enabled = false;

        services.AddProblemDetails();
        services.AddExceptionHandler<ApiExceptionHandler>();
        services.ConfigureHttpJsonOptions(options => options.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));

        return services;
    }
}
