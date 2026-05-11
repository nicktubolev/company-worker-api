using System.Text.Json;
using Azure.Messaging.ServiceBus;

namespace CompanyWorkerApi.Platform.Messaging;

public sealed class ServiceBusEntityMutationPublisher : IEntityMutationPublisher, IAsyncDisposable
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    private readonly ServiceBusSender _sender;

    public ServiceBusEntityMutationPublisher(ServiceBusClient client, AzureServiceBusMessagingOptions options)
    {
        _sender = client.CreateSender(options.EntityMutationsQueue);
    }

    public async Task PublishAsync(EntityMutationMessage message, CancellationToken ct = default)
    {
        var bytes = JsonSerializer.SerializeToUtf8Bytes(message, JsonOptions);
        var sbMessage = new ServiceBusMessage(new BinaryData(bytes))
        {
            ContentType = "application/json"
        };
        await _sender.SendMessageAsync(sbMessage, ct).ConfigureAwait(false);
    }

    public ValueTask DisposeAsync() => _sender.DisposeAsync();
}
