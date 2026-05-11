using CompanyWorkerApi.Model;
using CompanyWorkerApi.Platform.BlobStorage;
using CompanyWorkerApi.Model.CompanyCorporationGroupLink;
using CompanyWorkerApi.Orchestrator.CompanyCorporationGroupLink;
using Moq;
using Xunit;

namespace CompanyWorkerApi.UnitTests;

public class CompanyCorporationGroupLinkOrchestratorTests
{
    private static Model.Company Company(int id) => new()
    {
        Id = id,
        Name = "Co",
        FoundedAt = new DateTime(2020, 1, 1),
        EmployeeCount = 1,
        IsActive = true
    };

    private static Model.CorporationGroup Group(string id) => new()
    {
        Id = id,
        GroupCode = "CG-1",
        Name = "G",
        HeadquartersCountry = "UA",
        FoundedYear = 2000,
        AnnualRevenueMlnUsd = 1,
        IsPublic = true,
        LastAuditAt = DateTime.UtcNow
    };

    [Fact]
    public async Task CreateAsync_WhenEntitiesExistAndBlobMissing_UploadsAndReturnsDto()
    {
        const int companyId = 1;
        const string groupId = "abc";
        var expectedPath = CompanyCorporationGroupLinkBlobPath.Build(companyId, groupId);

        var companies = new Mock<ICompanyRepository>();
        companies.Setup(c => c.GetByIdAsync(companyId, It.IsAny<CancellationToken>())).ReturnsAsync(Company(companyId));
        var groups = new Mock<ICorporationGroupRepository>();
        groups.Setup(g => g.GetByIdAsync(groupId, It.IsAny<CancellationToken>())).ReturnsAsync(Group(groupId));
        var blob = new Mock<IBlobStorage>();
        blob.Setup(b => b.ExistsAsync(expectedPath, It.IsAny<CancellationToken>())).ReturnsAsync(false);
        blob.Setup(b => b.UploadOrReplaceAsync(expectedPath, It.IsAny<Stream>(), "application/json", It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var sut = new CompanyCorporationGroupLinkOrchestrator(companies.Object, groups.Object, blob.Object);
        var result = await sut.CreateAsync(companyId, groupId, new CompanyCorporationGroupLinkCreateDto("n1", "member"));

        Assert.Equal(companyId, result.CompanyId);
        Assert.Equal(groupId, result.CorporationGroupId);
        Assert.Equal("n1", result.Notes);
        Assert.Equal("member", result.RelationshipType);
        blob.Verify(b => b.UploadOrReplaceAsync(expectedPath, It.IsAny<Stream>(), "application/json", It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task CreateAsync_WhenCompanyMissing_ThrowsEntityNotFound()
    {
        var companies = new Mock<ICompanyRepository>();
        companies.Setup(c => c.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync((Model.Company?)null);
        var groups = new Mock<ICorporationGroupRepository>();
        var blob = new Mock<IBlobStorage>();
        var sut = new CompanyCorporationGroupLinkOrchestrator(companies.Object, groups.Object, blob.Object);

        await Assert.ThrowsAsync<EntityNotFound>(() =>
            sut.CreateAsync(1, "g", new CompanyCorporationGroupLinkCreateDto("a", "b")));
        blob.Verify(b => b.UploadOrReplaceAsync(It.IsAny<string>(), It.IsAny<Stream>(), It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task CreateAsync_WhenGroupMissing_ThrowsEntityNotFound()
    {
        var companies = new Mock<ICompanyRepository>();
        companies.Setup(c => c.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(Company(1));
        var groups = new Mock<ICorporationGroupRepository>();
        groups.Setup(g => g.GetByIdAsync("g", It.IsAny<CancellationToken>())).ReturnsAsync((Model.CorporationGroup?)null);
        var blob = new Mock<IBlobStorage>();
        var sut = new CompanyCorporationGroupLinkOrchestrator(companies.Object, groups.Object, blob.Object);

        await Assert.ThrowsAsync<EntityNotFound>(() =>
            sut.CreateAsync(1, "g", new CompanyCorporationGroupLinkCreateDto("a", "b")));
        blob.Verify(b => b.ExistsAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task CreateAsync_WhenBlobExists_ThrowsEntityConflict()
    {
        const int companyId = 2;
        const string groupId = "g2";
        var path = CompanyCorporationGroupLinkBlobPath.Build(companyId, groupId);
        var companies = new Mock<ICompanyRepository>();
        companies.Setup(c => c.GetByIdAsync(companyId, It.IsAny<CancellationToken>())).ReturnsAsync(Company(companyId));
        var groups = new Mock<ICorporationGroupRepository>();
        groups.Setup(g => g.GetByIdAsync(groupId, It.IsAny<CancellationToken>())).ReturnsAsync(Group(groupId));
        var blob = new Mock<IBlobStorage>();
        blob.Setup(b => b.ExistsAsync(path, It.IsAny<CancellationToken>())).ReturnsAsync(true);
        var sut = new CompanyCorporationGroupLinkOrchestrator(companies.Object, groups.Object, blob.Object);

        await Assert.ThrowsAsync<EntityConflict>(() =>
            sut.CreateAsync(companyId, groupId, new CompanyCorporationGroupLinkCreateDto("a", "b")));
        blob.Verify(b => b.UploadOrReplaceAsync(It.IsAny<string>(), It.IsAny<Stream>(), It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task UpdateAsync_WhenBlobMissing_ThrowsEntityNotFound()
    {
        var path = CompanyCorporationGroupLinkBlobPath.Build(1, "x");
        var companies = new Mock<ICompanyRepository>();
        companies.Setup(c => c.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(Company(1));
        var groups = new Mock<ICorporationGroupRepository>();
        groups.Setup(g => g.GetByIdAsync("x", It.IsAny<CancellationToken>())).ReturnsAsync(Group("x"));
        var blob = new Mock<IBlobStorage>();
        blob.Setup(b => b.ExistsAsync(path, It.IsAny<CancellationToken>())).ReturnsAsync(false);
        var sut = new CompanyCorporationGroupLinkOrchestrator(companies.Object, groups.Object, blob.Object);

        await Assert.ThrowsAsync<EntityNotFound>(() =>
            sut.UpdateAsync(1, "x", new CompanyCorporationGroupLinkUpdateDto("a", "b")));
    }

    [Fact]
    public async Task UpdateAsync_WhenBlobExists_ReplacesContent()
    {
        const int companyId = 3;
        const string groupId = "g3";
        var path = CompanyCorporationGroupLinkBlobPath.Build(companyId, groupId);
        var companies = new Mock<ICompanyRepository>();
        companies.Setup(c => c.GetByIdAsync(companyId, It.IsAny<CancellationToken>())).ReturnsAsync(Company(companyId));
        var groups = new Mock<ICorporationGroupRepository>();
        groups.Setup(g => g.GetByIdAsync(groupId, It.IsAny<CancellationToken>())).ReturnsAsync(Group(groupId));
        var blob = new Mock<IBlobStorage>();
        blob.Setup(b => b.ExistsAsync(path, It.IsAny<CancellationToken>())).ReturnsAsync(true);
        blob.Setup(b => b.UploadOrReplaceAsync(path, It.IsAny<Stream>(), "application/json", It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);
        var sut = new CompanyCorporationGroupLinkOrchestrator(companies.Object, groups.Object, blob.Object);

        var result = await sut.UpdateAsync(companyId, groupId, new CompanyCorporationGroupLinkUpdateDto("new", "affiliate"));

        Assert.Equal("new", result.Notes);
        Assert.Equal("affiliate", result.RelationshipType);
        blob.Verify(b => b.UploadOrReplaceAsync(path, It.IsAny<Stream>(), "application/json", It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_WhenBlobMissing_ThrowsEntityNotFound()
    {
        var path = CompanyCorporationGroupLinkBlobPath.Build(9, "z");
        var companies = new Mock<ICompanyRepository>();
        var groups = new Mock<ICorporationGroupRepository>();
        var blob = new Mock<IBlobStorage>();
        blob.Setup(b => b.ExistsAsync(path, It.IsAny<CancellationToken>())).ReturnsAsync(false);
        var sut = new CompanyCorporationGroupLinkOrchestrator(companies.Object, groups.Object, blob.Object);

        await Assert.ThrowsAsync<EntityNotFound>(() => sut.DeleteAsync(9, "z"));
        blob.Verify(b => b.DeleteAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task DeleteAsync_WhenBlobExists_DeletesBlob()
    {
        const int companyId = 4;
        const string groupId = "g4";
        var path = CompanyCorporationGroupLinkBlobPath.Build(companyId, groupId);
        var companies = new Mock<ICompanyRepository>();
        var groups = new Mock<ICorporationGroupRepository>();
        var blob = new Mock<IBlobStorage>();
        blob.Setup(b => b.ExistsAsync(path, It.IsAny<CancellationToken>())).ReturnsAsync(true);
        blob.Setup(b => b.DeleteAsync(path, It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
        var sut = new CompanyCorporationGroupLinkOrchestrator(companies.Object, groups.Object, blob.Object);

        await sut.DeleteAsync(companyId, groupId);

        blob.Verify(b => b.DeleteAsync(path, It.IsAny<CancellationToken>()), Times.Once);
    }
}
