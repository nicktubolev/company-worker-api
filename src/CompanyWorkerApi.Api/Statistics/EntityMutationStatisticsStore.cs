using CompanyWorkerApi.Model;
using CompanyWorkerApi.Platform.Messaging;

namespace CompanyWorkerApi.Api.Statistics;

public sealed class EntityMutationStatisticsStore : IEntityMutationStatisticsStore
{
    private long _companyCreated;
    private long _companyUpdated;
    private long _corporationGroupCreated;
    private long _corporationGroupUpdated;

    public DateTimeOffset ServiceStartedAtUtc { get; } = DateTimeOffset.UtcNow;

    public void Record(EntityMutationMessage message)
    {
        switch (message.EntityType)
        {
            case EntityMutationEntityType.Company when message.Mutation == EntityMutationKind.Created:
                Interlocked.Increment(ref _companyCreated);
                break;
            case EntityMutationEntityType.Company when message.Mutation == EntityMutationKind.Updated:
                Interlocked.Increment(ref _companyUpdated);
                break;
            case EntityMutationEntityType.CorporationGroup when message.Mutation == EntityMutationKind.Created:
                Interlocked.Increment(ref _corporationGroupCreated);
                break;
            case EntityMutationEntityType.CorporationGroup when message.Mutation == EntityMutationKind.Updated:
                Interlocked.Increment(ref _corporationGroupUpdated);
                break;
        }
    }

    public EntityMutationStatisticsResponseDto GetSnapshot() =>
        new(
            Interlocked.Read(ref _companyCreated),
            Interlocked.Read(ref _companyUpdated),
            Interlocked.Read(ref _corporationGroupCreated),
            Interlocked.Read(ref _corporationGroupUpdated),
            ServiceStartedAtUtc);
}
