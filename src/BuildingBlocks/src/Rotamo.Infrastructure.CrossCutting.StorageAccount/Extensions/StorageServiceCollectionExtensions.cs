using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Rotamo.Infrastructure.Core.Abstractions;
using Rotamo.Infrastructure.CrossCutting.StorageAccount.Providers;

namespace Rotamo.Infrastructure.CrossCutting.StorageAccount.Extensions;

/// <summary>Registration of the Azure Blob storage provider.</summary>
public static class StorageServiceCollectionExtensions
{
    /// <summary>
    /// Registers <see cref="IStorageProvider"/> over Azure Blob Storage. It needs a <c>BlobServiceClient</c>, which the
    /// Aspire integration (<c>AddAzureBlobServiceClient</c>) registers, and a <see cref="TimeProvider"/>.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The same service collection, for chaining.</returns>
    public static IServiceCollection AddAzureBlobStorageProvider(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);

        services.TryAddSingleton(TimeProvider.System);
        services.TryAddSingleton<IStorageProvider, AzureBlobStorageProvider>();
        return services;
    }
}
