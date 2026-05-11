using CompanyWorkerApi.Model;
using CompanyWorkerApi.Platform.Messaging;

namespace CompanyWorkerApi.Api.Statistics;

public interface IEntityMutationStatisticsStore
{
    void Record(EntityMutationMessage message);

    EntityMutationStatisticsResponseDto GetSnapshot();
}
