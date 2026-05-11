using CompanyWorkerApi.Model;
using CompanyWorkerApi.Orchestrator.CorporationGroup;
using Moq;

namespace CompanyWorkerApi.UnitTests;

public class CorporationGroupOrchestratorTests
{
    private static Model.CorporationGroup Group(string id) => new()
    {
        Id = id,
        GroupCode = "CG-1",
        Name = "Sample Group",
        HeadquartersCountry = "Ukraine",
        FoundedYear = 2000,
        AnnualRevenueMlnUsd = 100m,
        IsPublic = true,
        LastAuditAt = DateTime.UtcNow
    };

    [Fact]
    public async Task GetAllAsync_NormalizesPaging_AndCallsRepositoryWithNormalizedValues()
    {
        var repo = new Mock<ICorporationGroupRepository>();
        repo.Setup(r => r.CountAsync(It.IsAny<CancellationToken>())).ReturnsAsync(0);
        repo.Setup(r => r.GetAllAsync(0, 10, It.IsAny<CancellationToken>())).ReturnsAsync(new List<Model.CorporationGroup>());
        var uow = new Mock<IUnitOfWork>();
        var sut = new CorporationGroupOrchestrator(repo.Object, uow.Object);

        var result = await sut.GetAllAsync(0, 101);

        Assert.Equal(1, result.Page);
        Assert.Equal(10, result.PageSize);
        repo.Verify(r => r.GetAllAsync(0, 10, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_WhenNotFound_ThrowsEntityNotFound()
    {
        var repo = new Mock<ICorporationGroupRepository>();
        repo.Setup(r => r.GetByIdAsync("missing", It.IsAny<CancellationToken>())).ReturnsAsync((Model.CorporationGroup?)null);
        var uow = new Mock<IUnitOfWork>();
        var sut = new CorporationGroupOrchestrator(repo.Object, uow.Object);

        var dto = new CorporationGroupUpdateDto("CG-2", "Name", "Poland", 2011, 22m, false, DateTime.UtcNow);
        await Assert.ThrowsAsync<EntityNotFound>(() => sut.UpdateAsync("missing", dto));
    }

    [Fact]
    public async Task DeleteAsync_WhenNotFound_ThrowsEntityNotFound_AndDoesNotDelete()
    {
        var repo = new Mock<ICorporationGroupRepository>();
        repo.Setup(r => r.ExistsAsync("missing", It.IsAny<CancellationToken>())).ReturnsAsync(false);
        var uow = new Mock<IUnitOfWork>();
        var sut = new CorporationGroupOrchestrator(repo.Object, uow.Object);

        await Assert.ThrowsAsync<EntityNotFound>(() => sut.DeleteAsync("missing"));
        repo.Verify(r => r.DeleteAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task DeleteAsync_WhenFound_DeletesAndSaves()
    {
        var repo = new Mock<ICorporationGroupRepository>();
        repo.Setup(r => r.ExistsAsync("id-1", It.IsAny<CancellationToken>())).ReturnsAsync(true);
        repo.Setup(r => r.DeleteAsync("id-1", It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
        var uow = new Mock<IUnitOfWork>();
        uow.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
        var sut = new CorporationGroupOrchestrator(repo.Object, uow.Object);

        await sut.DeleteAsync("id-1");

        repo.Verify(r => r.DeleteAsync("id-1", It.IsAny<CancellationToken>()), Times.Once);
        uow.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_WhenFound_UpdatesAndReturnsDto()
    {
        var entity = Group("id-2");
        var repo = new Mock<ICorporationGroupRepository>();
        repo.Setup(r => r.GetByIdAsync("id-2", It.IsAny<CancellationToken>())).ReturnsAsync(entity);
        var uow = new Mock<IUnitOfWork>();
        uow.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
        var sut = new CorporationGroupOrchestrator(repo.Object, uow.Object);

        var dto = new CorporationGroupUpdateDto("CG-55", "Updated Group", "Germany", 1995, 550.4m, true, DateTime.UtcNow);
        var result = await sut.UpdateAsync("id-2", dto);

        Assert.Equal("CG-55", result.GroupCode);
        Assert.Equal("Updated Group", result.Name);
        Assert.Equal(550.4m, result.AnnualRevenueMlnUsd);
    }
}
