using System.Net;
using System.Net.Http.Json;
using CompanyWorkerApi.Model;

namespace CompanyWorkerApi.IntegrationTests;

[Collection(nameof(EntityMutationStatisticsCollection))]
public class EntityMutationStatisticsEndpointsTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public EntityMutationStatisticsEndpointsTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetEntityMutations_Returns200AndStructure()
    {
        var get = await _client.GetAsync("/api/v1/statistics/entity-mutations");
        Assert.Equal(HttpStatusCode.OK, get.StatusCode);
        var body = await get.Content.ReadFromJsonAsync<EntityMutationStatisticsResponseDto>();
        Assert.NotNull(body);
        Assert.True(body.CompanyCreated >= 0);
        Assert.True(body.ServiceStartedAtUtc <= DateTimeOffset.UtcNow);
    }

    [Fact]
    public async Task PostCompany_ThenGetStatistics_IncrementsCompanyCreated()
    {
        var beforeResp = await _client.GetAsync("/api/v1/statistics/entity-mutations");
        beforeResp.EnsureSuccessStatusCode();
        var before = await beforeResp.Content.ReadFromJsonAsync<EntityMutationStatisticsResponseDto>();
        Assert.NotNull(before);

        var post = await _client.PostAsJsonAsync("/api/v1/companies", new
        {
            name = $"StatsCo-{Guid.NewGuid():N}",
            foundedAt = new DateTime(2020, 1, 1),
            employeeCount = 1,
            isActive = true
        });
        post.EnsureSuccessStatusCode();

        var afterResp = await _client.GetAsync("/api/v1/statistics/entity-mutations");
        afterResp.EnsureSuccessStatusCode();
        var after = await afterResp.Content.ReadFromJsonAsync<EntityMutationStatisticsResponseDto>();
        Assert.NotNull(after);
        Assert.Equal(before.CompanyCreated + 1, after.CompanyCreated);
    }

    [Fact]
    public async Task PutCompany_ThenGetStatistics_IncrementsCompanyUpdated()
    {
        var create = await _client.PostAsJsonAsync("/api/v1/companies", new
        {
            name = $"StatsUp-{Guid.NewGuid():N}",
            foundedAt = new DateTime(2019, 1, 1),
            employeeCount = 1,
            isActive = true
        });
        create.EnsureSuccessStatusCode();
        var created = await create.Content.ReadFromJsonAsync<CompanyResponseDto>();
        Assert.NotNull(created);

        var beforeResp = await _client.GetAsync("/api/v1/statistics/entity-mutations");
        beforeResp.EnsureSuccessStatusCode();
        var before = await beforeResp.Content.ReadFromJsonAsync<EntityMutationStatisticsResponseDto>();
        Assert.NotNull(before);

        var put = await _client.PutAsJsonAsync($"/api/v1/companies/{created.Id}", new
        {
            name = "Updated",
            foundedAt = new DateTime(2019, 6, 1),
            employeeCount = 2,
            isActive = false
        });
        put.EnsureSuccessStatusCode();

        var afterResp = await _client.GetAsync("/api/v1/statistics/entity-mutations");
        afterResp.EnsureSuccessStatusCode();
        var after = await afterResp.Content.ReadFromJsonAsync<EntityMutationStatisticsResponseDto>();
        Assert.NotNull(after);
        Assert.Equal(before.CompanyUpdated + 1, after.CompanyUpdated);
    }
}
