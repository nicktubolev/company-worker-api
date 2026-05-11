using System.Collections.Concurrent;
using CompanyWorkerApi.Platform.BlobStorage;

namespace CompanyWorkerApi.IntegrationTests;

public sealed class InMemoryBlobStorage : IBlobStorage
{
    private readonly ConcurrentDictionary<string, byte[]> _store = new(StringComparer.Ordinal);

    public Task UploadOrReplaceAsync(string blobName, Stream content, string contentType, CancellationToken ct = default)
    {
        using var ms = new MemoryStream();
        content.CopyTo(ms);
        _store[blobName] = ms.ToArray();
        return Task.CompletedTask;
    }

    public Task<byte[]?> DownloadAsync(string blobName, CancellationToken ct = default)
    {
        return Task.FromResult(_store.TryGetValue(blobName, out var bytes) ? bytes : null);
    }

    public Task<bool> ExistsAsync(string blobName, CancellationToken ct = default) =>
        Task.FromResult(_store.ContainsKey(blobName));

    public Task DeleteAsync(string blobName, CancellationToken ct = default)
    {
        _store.TryRemove(blobName, out _);
        return Task.CompletedTask;
    }
}
