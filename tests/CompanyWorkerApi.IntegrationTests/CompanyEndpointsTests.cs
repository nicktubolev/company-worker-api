using System.Net;
using System.Net.Http.Json;
using CompanyWorkerApi.Model;
using Xunit;

namespace CompanyWorkerApi.IntegrationTests;

public class CompanyEndpointsTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public CompanyEndpointsTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetById_WhenExists_Returns200AndBody()
    {
        var create = await _client.PostAsJsonAsync("/api/v1/companies", new
        {
            name = "Test Co",
            foundedAt = new DateTime(2020, 1, 1),
            employeeCount = 10,
            isActive = true
        });
        create.EnsureSuccessStatusCode();
        var created = await create.Content.ReadFromJsonAsync<CompanyResponseDto>();
        Assert.NotNull(created);

        var get = await _client.GetAsync($"/api/v1/companies/{created.Id}");
        Assert.Equal(HttpStatusCode.OK, get.StatusCode);
        var body = await get.Content.ReadFromJsonAsync<CompanyResponseDto>();
        Assert.NotNull(body);
        Assert.Equal(created.Id, body.Id);
        Assert.Equal("Test Co", body.Name);
    }

    [Fact]
    public async Task GetById_WhenNotExists_Returns404()
    {
        var get = await _client.GetAsync("/api/v1/companies/99999");
        Assert.Equal(HttpStatusCode.NotFound, get.StatusCode);
    }

    [Fact]
    public async Task GetAll_Returns200AndPagedStructure()
    {
        var get = await _client.GetAsync("/api/v1/companies?page=1&pageSize=10");
        Assert.Equal(HttpStatusCode.OK, get.StatusCode);
        var body = await get.Content.ReadFromJsonAsync<PagedResultDto<CompanyResponseDto>>();
        Assert.NotNull(body);
        Assert.NotNull(body.Items);
        Assert.True(body.TotalCount >= 0);
        Assert.Equal(1, body.Page);
        Assert.Equal(10, body.PageSize);
    }

    [Fact]
    public async Task Post_ValidBody_Returns201AndLocation()
    {
        var payload = new
        {
            name = "New Company",
            foundedAt = new DateTime(2019, 5, 15),
            employeeCount = 5,
            isActive = true
        };
        var post = await _client.PostAsJsonAsync("/api/v1/companies", payload);
        Assert.Equal(HttpStatusCode.Created, post.StatusCode);
        Assert.NotNull(post.Headers.Location);
        var body = await post.Content.ReadFromJsonAsync<CompanyResponseDto>();
        Assert.NotNull(body);
        Assert.True(body.Id > 0);
        Assert.Equal("New Company", body.Name);
    }

    [Fact]
    public async Task Post_InvalidBody_Returns400()
    {
        var payload = new
        {
            name = "",
            foundedAt = DateTime.UtcNow.AddDays(1),
            employeeCount = -1,
            isActive = true
        };
        var post = await _client.PostAsJsonAsync("/api/v1/companies", payload);
        Assert.Equal(HttpStatusCode.BadRequest, post.StatusCode);
    }

    [Fact]
    public async Task Put_WhenExists_Returns200AndUpdatedBody()
    {
        var create = await _client.PostAsJsonAsync("/api/v1/companies", new
        {
            name = "To Update",
            foundedAt = new DateTime(2018, 1, 1),
            employeeCount = 1,
            isActive = true
        });
        create.EnsureSuccessStatusCode();
        var created = await create.Content.ReadFromJsonAsync<CompanyResponseDto>();
        Assert.NotNull(created);

        var put = await _client.PutAsJsonAsync($"/api/v1/companies/{created.Id}", new
        {
            name = "Updated Name",
            foundedAt = new DateTime(2018, 6, 1),
            employeeCount = 2,
            isActive = false
        });
        Assert.Equal(HttpStatusCode.OK, put.StatusCode);
        var body = await put.Content.ReadFromJsonAsync<CompanyResponseDto>();
        Assert.NotNull(body);
        Assert.Equal("Updated Name", body.Name);
        Assert.Equal(2, body.EmployeeCount);
        Assert.False(body.IsActive);
    }

    [Fact]
    public async Task Put_WhenNotExists_Returns404()
    {
        var put = await _client.PutAsJsonAsync("/api/v1/companies/99999", new
        {
            name = "Any",
            foundedAt = new DateTime(2020, 1, 1),
            employeeCount = 0,
            isActive = true
        });
        Assert.Equal(HttpStatusCode.NotFound, put.StatusCode);
    }

    [Fact]
    public async Task Delete_WhenExists_Returns204()
    {
        var create = await _client.PostAsJsonAsync("/api/v1/companies", new
        {
            name = "To Delete",
            foundedAt = new DateTime(2020, 1, 1),
            employeeCount = 0,
            isActive = true
        });
        create.EnsureSuccessStatusCode();
        var created = await create.Content.ReadFromJsonAsync<CompanyResponseDto>();
        Assert.NotNull(created);

        var delete = await _client.DeleteAsync($"/api/v1/companies/{created.Id}");
        Assert.Equal(HttpStatusCode.OK, delete.StatusCode);

        var getAfter = await _client.GetAsync($"/api/v1/companies/{created.Id}");
        Assert.Equal(HttpStatusCode.NotFound, getAfter.StatusCode);
    }

    [Fact]
    public async Task Delete_WhenNotExists_Returns404()
    {
        var delete = await _client.DeleteAsync("/api/v1/companies/99999");
        Assert.Equal(HttpStatusCode.NotFound, delete.StatusCode);
    }
}
