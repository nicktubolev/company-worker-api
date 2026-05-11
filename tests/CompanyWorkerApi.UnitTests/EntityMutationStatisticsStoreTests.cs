using CompanyWorkerApi.Api.Statistics;
using CompanyWorkerApi.Model;
using CompanyWorkerApi.Platform.Messaging;
using Xunit;

namespace CompanyWorkerApi.UnitTests;

public class EntityMutationStatisticsStoreTests
{
    [Fact]
    public void Record_IncrementsCompanyCreated()
    {
        var sut = new EntityMutationStatisticsStore();
        sut.Record(new EntityMutationMessage(EntityMutationEntityType.Company, EntityMutationKind.Created, "1", DateTime.UtcNow));
        var snap = sut.GetSnapshot();
        Assert.Equal(1, snap.CompanyCreated);
        Assert.Equal(0, snap.CompanyUpdated);
    }

    [Fact]
    public void GetSnapshot_IsThreadSafe()
    {
        var sut = new EntityMutationStatisticsStore();
        var tasks = Enumerable.Range(0, 100).Select(_ => Task.Run(() =>
        {
            sut.Record(new EntityMutationMessage(
                EntityMutationEntityType.CorporationGroup,
                EntityMutationKind.Updated,
                "x",
                DateTime.UtcNow));
        })).ToArray();
        Task.WaitAll(tasks);
        var snap = sut.GetSnapshot();
        Assert.Equal(100, snap.CorporationGroupUpdated);
    }
}
