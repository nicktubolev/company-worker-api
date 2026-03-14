using System.Net;
using System.Net.Http.Json;
using CompanyWorkerApi.Model;
using Xunit;

namespace CompanyWorkerApi.IntegrationTests;

public class WorkerEndpointsTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public WorkerEndpointsTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    private async Task<int> CreateCompanyAsync()
    {
        var create = await _client.PostAsJsonAsync("/api/companies", new
        {
            name = "Worker Test Co",
            foundedAt = new DateTime(2020, 1, 1),
            employeeCount = 10,
            isActive = true
        });
        create.EnsureSuccessStatusCode();
        var company = await create.Content.ReadFromJsonAsync<CompanyResponseDto>();
        Assert.NotNull(company);
        return company.Id;
    }

    [Fact]
    public async Task GetById_WhenExists_Returns200AndBody()
    {
        var companyId = await CreateCompanyAsync();
        var create = await _client.PostAsJsonAsync("/api/workers", new
        {
            fullName = "John Doe",
            hireDate = new DateTime(2021, 1, 1),
            position = "Developer",
            salary = 5000m,
            companyId = companyId
        });
        create.EnsureSuccessStatusCode();
        var created = await create.Content.ReadFromJsonAsync<WorkerResponseDto>();
        Assert.NotNull(created);

        var get = await _client.GetAsync($"/api/workers/{created.Id}");
        Assert.Equal(HttpStatusCode.OK, get.StatusCode);
        var body = await get.Content.ReadFromJsonAsync<WorkerResponseDto>();
        Assert.NotNull(body);
        Assert.Equal(created.Id, body.Id);
        Assert.Equal("John Doe", body.FullName);
    }

    [Fact]
    public async Task GetById_WhenNotExists_Returns404()
    {
        var get = await _client.GetAsync("/api/workers/99999");
        Assert.Equal(HttpStatusCode.NotFound, get.StatusCode);
    }

    [Fact]
    public async Task GetAll_Returns200AndPagedStructure()
    {
        var get = await _client.GetAsync("/api/workers?page=1&pageSize=10");
        Assert.Equal(HttpStatusCode.OK, get.StatusCode);
        var body = await get.Content.ReadFromJsonAsync<PagedResultDto<WorkerResponseDto>>();
        Assert.NotNull(body);
        Assert.NotNull(body.Items);
        Assert.True(body.TotalCount >= 0);
        Assert.Equal(1, body.Page);
        Assert.Equal(10, body.PageSize);
    }

    [Fact]
    public async Task Post_ValidBodyAndExistingCompany_Returns201()
    {
        var companyId = await CreateCompanyAsync();
        var payload = new
        {
            fullName = "Jane Doe",
            hireDate = new DateTime(2022, 3, 1),
            position = "Manager",
            salary = 7000m,
            companyId
        };
        var post = await _client.PostAsJsonAsync("/api/workers", payload);
        Assert.Equal(HttpStatusCode.Created, post.StatusCode);
        Assert.NotNull(post.Headers.Location);
        var body = await post.Content.ReadFromJsonAsync<WorkerResponseDto>();
        Assert.NotNull(body);
        Assert.True(body.Id > 0);
        Assert.Equal("Jane Doe", body.FullName);
    }

    [Fact]
    public async Task Post_NonExistingCompanyId_Returns404()
    {
        var payload = new
        {
            fullName = "Orphan",
            hireDate = new DateTime(2020, 1, 1),
            position = "Dev",
            salary = 1000m,
            companyId = 99999
        };
        var post = await _client.PostAsJsonAsync("/api/workers", payload);
        Assert.Equal(HttpStatusCode.NotFound, post.StatusCode);
    }

    [Fact]
    public async Task Put_WhenExists_Returns200AndUpdatedBody()
    {
        var companyId = await CreateCompanyAsync();
        var create = await _client.PostAsJsonAsync("/api/workers", new
        {
            fullName = "Original",
            hireDate = new DateTime(2021, 1, 1),
            position = "Junior",
            salary = 3000m,
            companyId
        });
        create.EnsureSuccessStatusCode();
        var created = await create.Content.ReadFromJsonAsync<WorkerResponseDto>();
        Assert.NotNull(created);

        var put = await _client.PutAsJsonAsync($"/api/workers/{created.Id}", new
        {
            fullName = "Updated Name",
            hireDate = new DateTime(2021, 6, 1),
            position = "Senior",
            salary = 6000m,
            companyId
        });
        Assert.Equal(HttpStatusCode.OK, put.StatusCode);
        var body = await put.Content.ReadFromJsonAsync<WorkerResponseDto>();
        Assert.NotNull(body);
        Assert.Equal("Updated Name", body.FullName);
        Assert.Equal("Senior", body.Position);
        Assert.Equal(6000m, body.Salary);
    }

    [Fact]
    public async Task Put_WhenNotExists_Returns404()
    {
        var companyId = await CreateCompanyAsync();
        var put = await _client.PutAsJsonAsync("/api/workers/99999", new
        {
            fullName = "Any",
            hireDate = new DateTime(2020, 1, 1),
            position = "Dev",
            salary = 1000m,
            companyId
        });
        Assert.Equal(HttpStatusCode.NotFound, put.StatusCode);
    }

    [Fact]
    public async Task Delete_WhenExists_Returns204()
    {
        var companyId = await CreateCompanyAsync();
        var create = await _client.PostAsJsonAsync("/api/workers", new
        {
            fullName = "To Delete",
            hireDate = new DateTime(2021, 1, 1),
            position = "Temp",
            salary = 1000m,
            companyId
        });
        create.EnsureSuccessStatusCode();
        var created = await create.Content.ReadFromJsonAsync<WorkerResponseDto>();
        Assert.NotNull(created);

        var delete = await _client.DeleteAsync($"/api/workers/{created.Id}");
        Assert.Equal(HttpStatusCode.NoContent, delete.StatusCode);

        var getAfter = await _client.GetAsync($"/api/workers/{created.Id}");
        Assert.Equal(HttpStatusCode.NotFound, getAfter.StatusCode);
    }

    [Fact]
    public async Task Delete_WhenNotExists_Returns404()
    {
        var delete = await _client.DeleteAsync("/api/workers/99999");
        Assert.Equal(HttpStatusCode.NotFound, delete.StatusCode);
    }
}
