using System.Net;
using System.Net.Http.Json;
using CompanyWorkerApi.Model;
using CompanyWorkerApi.Model.CompanyCorporationGroupLink;

namespace CompanyWorkerApi.IntegrationTests;

[Collection(nameof(CompanyCorporationGroupLinkCollection))]
public class CompanyCorporationGroupLinkEndpointsTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public CompanyCorporationGroupLinkEndpointsTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    private static string NewGroupCode() =>
        "CG-" + Guid.NewGuid().ToString("N").ToUpperInvariant()[..8];

    private async Task<(int CompanyId, string GroupId)> SeedCompanyAndGroupAsync()
    {
        var company = await _client.PostAsJsonAsync("/api/v1/companies", new
        {
            name = $"LinkCo-{Guid.NewGuid():N}",
            foundedAt = new DateTime(2019, 1, 1),
            employeeCount = 5,
            isActive = true
        });
        company.EnsureSuccessStatusCode();
        var createdCompany = await company.Content.ReadFromJsonAsync<CompanyResponseDto>();
        Assert.NotNull(createdCompany);

        var group = await _client.PostAsJsonAsync("/api/v1/corporationgroups", new
        {
            groupCode = NewGroupCode(),
            name = "Link Group",
            headquartersCountry = "Ukraine",
            foundedYear = 2010,
            annualRevenueMlnUsd = 12.5m,
            isPublic = true,
            lastAuditAt = DateTime.UtcNow
        });
        group.EnsureSuccessStatusCode();
        var createdGroup = await group.Content.ReadFromJsonAsync<CorporationGroupResponseDto>();
        Assert.NotNull(createdGroup);

        return (createdCompany.Id, createdGroup.Id);
    }

    private static string LinkUrl(int companyId, string groupId) =>
        $"/api/v1/companies/{companyId}/corporation-groups/{groupId}/link";

    [Fact]
    public async Task Post_WhenEntitiesExist_Returns201AndBody()
    {
        var (companyId, groupId) = await SeedCompanyAndGroupAsync();
        var post = await _client.PostAsJsonAsync(LinkUrl(companyId, groupId), new
        {
            notes = "Primary membership",
            relationshipType = "member"
        });

        Assert.Equal(HttpStatusCode.Created, post.StatusCode);
        var body = await post.Content.ReadFromJsonAsync<CompanyCorporationGroupLinkResponseDto>();
        Assert.NotNull(body);
        Assert.Equal(companyId, body.CompanyId);
        Assert.Equal(groupId, body.CorporationGroupId);
        Assert.Equal("Primary membership", body.Notes);
        Assert.Equal("member", body.RelationshipType);
    }

    [Fact]
    public async Task Post_WhenCompanyMissing_Returns404()
    {
        var (_, groupId) = await SeedCompanyAndGroupAsync();
        var post = await _client.PostAsJsonAsync(LinkUrl(999_999, groupId), new
        {
            notes = "x",
            relationshipType = "member"
        });
        Assert.Equal(HttpStatusCode.NotFound, post.StatusCode);
    }

    [Fact]
    public async Task Post_WhenGroupMissing_Returns404()
    {
        var (companyId, _) = await SeedCompanyAndGroupAsync();
        var post = await _client.PostAsJsonAsync(LinkUrl(companyId, "nonexistentgroupid000000"), new
        {
            notes = "x",
            relationshipType = "member"
        });
        Assert.Equal(HttpStatusCode.NotFound, post.StatusCode);
    }

    [Fact]
    public async Task Post_SecondCreateSamePair_Returns409()
    {
        var (companyId, groupId) = await SeedCompanyAndGroupAsync();
        var payload = new { notes = "a", relationshipType = "member" };
        var first = await _client.PostAsJsonAsync(LinkUrl(companyId, groupId), payload);
        Assert.Equal(HttpStatusCode.Created, first.StatusCode);

        var second = await _client.PostAsJsonAsync(LinkUrl(companyId, groupId), payload);
        Assert.Equal(HttpStatusCode.Conflict, second.StatusCode);
    }

    [Fact]
    public async Task Put_WhenLinkExists_Returns200AndUpdatedBody()
    {
        var (companyId, groupId) = await SeedCompanyAndGroupAsync();
        await _client.PostAsJsonAsync(LinkUrl(companyId, groupId), new { notes = "old", relationshipType = "member" });

        var put = await _client.PutAsJsonAsync(LinkUrl(companyId, groupId), new
        {
            notes = "new notes",
            relationshipType = "affiliate"
        });

        Assert.Equal(HttpStatusCode.OK, put.StatusCode);
        var body = await put.Content.ReadFromJsonAsync<CompanyCorporationGroupLinkResponseDto>();
        Assert.NotNull(body);
        Assert.Equal("new notes", body.Notes);
        Assert.Equal("affiliate", body.RelationshipType);
    }

    [Fact]
    public async Task Put_WhenLinkMissing_Returns404()
    {
        var (companyId, groupId) = await SeedCompanyAndGroupAsync();
        var put = await _client.PutAsJsonAsync(LinkUrl(companyId, groupId), new
        {
            notes = "x",
            relationshipType = "member"
        });
        Assert.Equal(HttpStatusCode.NotFound, put.StatusCode);
    }

    [Fact]
    public async Task Delete_WhenExists_Returns204()
    {
        var (companyId, groupId) = await SeedCompanyAndGroupAsync();
        await _client.PostAsJsonAsync(LinkUrl(companyId, groupId), new { notes = "x", relationshipType = "member" });

        var delete = await _client.DeleteAsync(LinkUrl(companyId, groupId));

        Assert.Equal(HttpStatusCode.NoContent, delete.StatusCode);
    }

    [Fact]
    public async Task Delete_WhenMissing_Returns404()
    {
        var (companyId, groupId) = await SeedCompanyAndGroupAsync();
        var delete = await _client.DeleteAsync(LinkUrl(companyId, groupId));
        Assert.Equal(HttpStatusCode.NotFound, delete.StatusCode);
    }

    [Fact]
    public async Task Post_InvalidBody_Returns400()
    {
        var (companyId, groupId) = await SeedCompanyAndGroupAsync();
        var post = await _client.PostAsJsonAsync(LinkUrl(companyId, groupId), new
        {
            notes = "",
            relationshipType = ""
        });
        Assert.Equal(HttpStatusCode.BadRequest, post.StatusCode);
    }
}
