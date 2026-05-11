using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;

namespace CompanyWorkerApi.Platform.BlobStorage;

public class AzureBlobStorage : IBlobStorage
{
    private readonly BlobContainerClient _container;

    public AzureBlobStorage(BlobConfiguration configuration, BlobServiceClient client)
    {
        _container = client.GetBlobContainerClient(configuration.ContainerName);
    }

    public async Task UploadOrReplaceAsync(string blobName, Stream content, string contentType, CancellationToken ct = default)
    {
        await _container.CreateIfNotExistsAsync(cancellationToken: ct).ConfigureAwait(false);
        var blob = _container.GetBlobClient(blobName);
        await blob.UploadAsync(content, new BlobHttpHeaders { ContentType = contentType }, cancellationToken: ct)
            .ConfigureAwait(false);
    }

    public async Task<byte[]?> DownloadAsync(string blobName, CancellationToken ct = default)
    {
        var blob = _container.GetBlobClient(blobName);
        if (!await blob.ExistsAsync(ct).ConfigureAwait(false))
            return null;

        await using var ms = new MemoryStream();
        await blob.DownloadToAsync(ms, ct).ConfigureAwait(false);
        return ms.ToArray();
    }

    public async Task<bool> ExistsAsync(string blobName, CancellationToken ct = default)
    {
        var response = await _container.GetBlobClient(blobName).ExistsAsync(ct).ConfigureAwait(false);
        return response.Value;
    }

    public async Task DeleteAsync(string blobName, CancellationToken ct = default)
    {
        await _container.GetBlobClient(blobName).DeleteIfExistsAsync(cancellationToken: ct).ConfigureAwait(false);
    }
}
