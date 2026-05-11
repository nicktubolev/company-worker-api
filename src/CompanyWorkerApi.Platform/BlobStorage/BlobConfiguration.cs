namespace CompanyWorkerApi.Platform.BlobStorage;

public class BlobConfiguration
{
    public const string SectionName = "BlobStorage";

    public string ConnectionString { get; set; } = string.Empty;

    public string ContainerName { get; set; } = "company-worker-links";
}
