using CompanyWorkerApi.Platform.Messaging;

namespace CompanyWorkerApi.Api.Statistics;

public sealed class InProcessEntityMutationPublisher(IEntityMutationStatisticsStore store) : IEntityMutationPublisher
{
    public Task PublishAsync(EntityMutationMessage message, CancellationToken ct = default)
    {
        store.Record(message);
        return Task.CompletedTask;
    }
}
