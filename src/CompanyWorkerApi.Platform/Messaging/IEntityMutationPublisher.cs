namespace CompanyWorkerApi.Platform.Messaging;

public interface IEntityMutationPublisher
{
    Task PublishAsync(EntityMutationMessage message, CancellationToken ct = default);
}
