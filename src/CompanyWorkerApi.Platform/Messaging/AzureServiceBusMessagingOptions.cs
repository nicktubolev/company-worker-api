namespace CompanyWorkerApi.Platform.Messaging;

public class AzureServiceBusMessagingOptions
{
    public const string SectionName = "AzureServiceBus";

    public string ConnectionString { get; set; } = string.Empty;

    public string EntityMutationsQueue { get; set; } = "entity-mutations";
}
