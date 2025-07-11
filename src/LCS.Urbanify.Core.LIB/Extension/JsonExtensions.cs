using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.DependencyInjection;

namespace LCS.Urbanify.Core.LIB.Extension;

public static class JsonExtensions
{
    public static IServiceCollection AddCustomJsonOptions(this IServiceCollection services)
    {
        services.AddSingleton(new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            Converters =
            {
                new JsonStringEnumConverter()
            }
        });
        return services;
    }
}