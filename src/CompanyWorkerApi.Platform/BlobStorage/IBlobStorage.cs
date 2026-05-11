namespace CompanyWorkerApi.Platform.BlobStorage;

public interface IBlobStorage
{
    Task UploadOrReplaceAsync(string blobName, Stream content, string contentType, CancellationToken ct = default);

    Task<byte[]?> DownloadAsync(string blobName, CancellationToken ct = default);

    Task<bool> ExistsAsync(string blobName, CancellationToken ct = default);

    Task DeleteAsync(string blobName, CancellationToken ct = default);
}
