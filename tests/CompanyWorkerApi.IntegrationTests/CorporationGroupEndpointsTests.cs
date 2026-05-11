using System.Net;
using System.Net.Http.Json;
using CompanyWorkerApi.Model;

namespace CompanyWorkerApi.IntegrationTests;

public class CorporationGroupEndpointsTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public CorporationGroupEndpointsTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Post_ValidBody_Returns201AndCreatedEntity()
    {
        var payload = new
        {
            groupCode = "CG-100",
            name = "North Star Holdings",
            headquartersCountry = "Poland",
            foundedYear = 2003,
            annualRevenueMlnUsd = 120.5m,
            isPublic = true,
            lastAuditAt = DateTime.UtcNow
        };

        var post = await _client.PostAsJsonAsync("/api/v1/corporationgroups", payload);

        Assert.Equal(HttpStatusCode.Created, post.StatusCode);
        var body = await post.Content.ReadFromJsonAsync<CorporationGroupResponseDto>();
        Assert.NotNull(body);
        Assert.False(string.IsNullOrWhiteSpace(body.Id));
    }

    [Fact]
    public async Task GetById_WhenExists_Returns200()
    {
        var create = await _client.PostAsJsonAsync("/api/v1/corporationgroups", new
        {
            groupCode = "CG-101",
            name = "Blue Ridge Group",
            headquartersCountry = "Germany",
            foundedYear = 1998,
            annualRevenueMlnUsd = 310.3m,
            isPublic = false,
            lastAuditAt = DateTime.UtcNow
        });
        create.EnsureSuccessStatusCode();
        var created = await create.Content.ReadFromJsonAsync<CorporationGroupResponseDto>();
        Assert.NotNull(created);

        var get = await _client.GetAsync($"/api/v1/corporationgroups/{created.Id}");

        Assert.Equal(HttpStatusCode.OK, get.StatusCode);
    }

    [Fact]
    public async Task GetAll_Returns200AndPagedStructure()
    {
        var get = await _client.GetAsync("/api/v1/corporationgroups?page=1&pageSize=10");

        Assert.Equal(HttpStatusCode.OK, get.StatusCode);
        var body = await get.Content.ReadFromJsonAsync<PagedResultDto<CorporationGroupResponseDto>>();
        Assert.NotNull(body);
        Assert.Equal(1, body.Page);
        Assert.Equal(10, body.PageSize);
    }

    [Fact]
    public async Task Put_WhenExists_Returns200AndUpdatedData()
    {
        var create = await _client.PostAsJsonAsync("/api/v1/corporationgroups", new
        {
            groupCode = "CG-102",
            name = "Atlas Capital",
            headquartersCountry = "France",
            foundedYear = 2001,
            annualRevenueMlnUsd = 98.1m,
            isPublic = true,
            lastAuditAt = DateTime.UtcNow
        });
        create.EnsureSuccessStatusCode();
        var created = await create.Content.ReadFromJsonAsync<CorporationGroupResponseDto>();
        Assert.NotNull(created);

        var put = await _client.PutAsJsonAsync($"/api/v1/corporationgroups/{created.Id}", new
        {
            groupCode = "CG-102",
            name = "Atlas Capital International",
            headquartersCountry = "France",
            foundedYear = 2001,
            annualRevenueMlnUsd = 140.2m,
            isPublic = true,
            lastAuditAt = DateTime.UtcNow
        });

        Assert.Equal(HttpStatusCode.OK, put.StatusCode);
        var body = await put.Content.ReadFromJsonAsync<CorporationGroupResponseDto>();
        Assert.NotNull(body);
        Assert.Equal("Atlas Capital International", body.Name);
        Assert.Equal(140.2m, body.AnnualRevenueMlnUsd);
    }

    [Fact]
    public async Task Delete_WhenExists_Returns204()
    {
        var create = await _client.PostAsJsonAsync("/api/v1/corporationgroups", new
        {
            groupCode = "CG-103",
            name = "Evergreen Ventures",
            headquartersCountry = "Spain",
            foundedYear = 2010,
            annualRevenueMlnUsd = 45m,
            isPublic = false,
            lastAuditAt = DateTime.UtcNow
        });
        create.EnsureSuccessStatusCode();
        var created = await create.Content.ReadFromJsonAsync<CorporationGroupResponseDto>();
        Assert.NotNull(created);

        var delete = await _client.DeleteAsync($"/api/v1/corporationgroups/{created.Id}");

        Assert.Equal(HttpStatusCode.NoContent, delete.StatusCode);
    }
}
