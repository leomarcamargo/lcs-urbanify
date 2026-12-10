using Azure;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Azure.Storage.Sas;
using Rotamo.Infrastructure.Core.Abstractions;
using Rotamo.Infrastructure.Core.Enums;

namespace Rotamo.Infrastructure.CrossCutting.StorageAccount.Providers;

/// <summary>
/// An <see cref="IStorageProvider"/> over Azure Blob Storage (Azurite locally). Containers are created on first use
/// and stay private.
/// </summary>
/// <param name="serviceClient">The blob service client, normally registered by the Aspire integration.</param>
/// <param name="timeProvider">The clock used to compute the SAS expiry.</param>
public sealed class AzureBlobStorageProvider(
    BlobServiceClient serviceClient,
    TimeProvider timeProvider) : IStorageProvider
{
    /// <inheritdoc />
    public async Task UploadAsync(
        string container,
        string name,
        Stream content,
        string contentType,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(content);

        var containerClient = serviceClient.GetBlobContainerClient(container);
        await containerClient.CreateIfNotExistsAsync(PublicAccessType.None, cancellationToken: cancellationToken).ConfigureAwait(false);

        var options = new BlobUploadOptions { HttpHeaders = new BlobHttpHeaders { ContentType = contentType } };
        await containerClient.GetBlobClient(name).UploadAsync(content, options, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc />
    public async Task<Stream?> DownloadAsync(
        string container,
        string name,
        CancellationToken cancellationToken = default)
    {
        try
        {
            return await serviceClient.GetBlobContainerClient(container).GetBlobClient(name)
                .OpenReadAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
        }
        catch (RequestFailedException exception) when (exception.Status == 404)
        {
            return null;
        }
    }

    /// <inheritdoc />
    public async Task<bool> DeleteAsync(
        string container,
        string name,
        CancellationToken cancellationToken = default)
    {
        var response = await serviceClient.GetBlobContainerClient(container).GetBlobClient(name)
            .DeleteIfExistsAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
        return response.Value;
    }

    /// <inheritdoc />
    public Uri CreateSignedUrl(
        string container,
        string name,
        StorageAccess access,
        TimeSpan validity)
    {
        if (validity <= TimeSpan.Zero)
        {
            throw new ArgumentOutOfRangeException(nameof(validity), validity, "The validity must be positive.");
        }

        var blobClient = serviceClient.GetBlobContainerClient(container).GetBlobClient(name);
        var permissions = access == StorageAccess.Read ? BlobSasPermissions.Read : BlobSasPermissions.Create | BlobSasPermissions.Write;

        return blobClient.GenerateSasUri(permissions, timeProvider.GetUtcNow().Add(validity));
    }
}
