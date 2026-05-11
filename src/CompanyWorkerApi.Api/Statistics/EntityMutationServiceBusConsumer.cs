using System.Text.Json;
using Azure.Messaging.ServiceBus;
using CompanyWorkerApi.Platform.Messaging;

namespace CompanyWorkerApi.Api.Statistics;

public sealed class EntityMutationServiceBusConsumer : BackgroundService
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    private readonly ServiceBusClient _client;
    private readonly AzureServiceBusMessagingOptions _options;
    private readonly IEntityMutationStatisticsStore _store;
    private readonly ILogger<EntityMutationServiceBusConsumer> _logger;

    public EntityMutationServiceBusConsumer(
        ServiceBusClient client,
        AzureServiceBusMessagingOptions options,
        IEntityMutationStatisticsStore store,
        ILogger<EntityMutationServiceBusConsumer> logger)
    {
        _client = client;
        _options = options;
        _store = store;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await using var processor = _client.CreateProcessor(_options.EntityMutationsQueue, new ServiceBusProcessorOptions());
        processor.ProcessMessageAsync += OnMessageAsync;
        processor.ProcessErrorAsync += OnErrorAsync;

        await processor.StartProcessingAsync(stoppingToken).ConfigureAwait(false);
        try
        {
            await Task.Delay(Timeout.InfiniteTimeSpan, stoppingToken).ConfigureAwait(false);
        }
        catch (OperationCanceledException)
        {
            // shutdown
        }
        finally
        {
            await processor.StopProcessingAsync(CancellationToken.None).ConfigureAwait(false);
            processor.ProcessMessageAsync -= OnMessageAsync;
            processor.ProcessErrorAsync -= OnErrorAsync;
        }
    }

    private Task OnErrorAsync(ProcessErrorEventArgs args)
    {
        _logger.LogError(args.Exception, "Service Bus processor error: {ErrorSource}", args.ErrorSource);
        return Task.CompletedTask;
    }

    private async Task OnMessageAsync(ProcessMessageEventArgs args)
    {
        try
        {
            var json = args.Message.Body.ToString();
            var message = JsonSerializer.Deserialize<EntityMutationMessage>(json, JsonOptions);
            if (message is not null)
            {
                _store.Record(message);
            }

            await args.CompleteMessageAsync(args.Message).ConfigureAwait(false);
        }
        catch (System.Exception ex)
        {
            _logger.LogError(ex, "Failed to process entity mutation message from Service Bus");
            await args.AbandonMessageAsync(args.Message).ConfigureAwait(false);
        }
    }
}
