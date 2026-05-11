using CompanyWorkerApi.Model;
using CompanyWorkerApi.Orchestrator.CorporationGroup;
using CompanyWorkerApi.Platform.Messaging;
using Moq;

namespace CompanyWorkerApi.UnitTests;

public class CorporationGroupOrchestratorTests
{
    private static Mock<IEntityMutationPublisher> CreatePublisherMock()
    {
        var m = new Mock<IEntityMutationPublisher>();
        m.Setup(p => p.PublishAsync(It.IsAny<EntityMutationMessage>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);
        return m;
    }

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
        var sut = new CorporationGroupOrchestrator(repo.Object, uow.Object, CreatePublisherMock().Object);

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
        var sut = new CorporationGroupOrchestrator(repo.Object, uow.Object, CreatePublisherMock().Object);

        var dto = new CorporationGroupUpdateDto("CG-2", "Name", "Poland", 2011, 22m, false, DateTime.UtcNow);
        await Assert.ThrowsAsync<EntityNotFound>(() => sut.UpdateAsync("missing", dto));
    }

    [Fact]
    public async Task DeleteAsync_WhenNotFound_ThrowsEntityNotFound_AndDoesNotDelete()
    {
        var repo = new Mock<ICorporationGroupRepository>();
        repo.Setup(r => r.ExistsAsync("missing", It.IsAny<CancellationToken>())).ReturnsAsync(false);
        var uow = new Mock<IUnitOfWork>();
        var sut = new CorporationGroupOrchestrator(repo.Object, uow.Object, CreatePublisherMock().Object);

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
        var sut = new CorporationGroupOrchestrator(repo.Object, uow.Object, CreatePublisherMock().Object);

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
        var publisher = CreatePublisherMock();
        var sut = new CorporationGroupOrchestrator(repo.Object, uow.Object, publisher.Object);

        var dto = new CorporationGroupUpdateDto("CG-55", "Updated Group", "Germany", 1995, 550.4m, true, DateTime.UtcNow);
        var result = await sut.UpdateAsync("id-2", dto);

        Assert.Equal("CG-55", result.GroupCode);
        Assert.Equal("Updated Group", result.Name);
        Assert.Equal(550.4m, result.AnnualRevenueMlnUsd);
        publisher.Verify(p => p.PublishAsync(
            It.Is<EntityMutationMessage>(m =>
                m.EntityType == EntityMutationEntityType.CorporationGroup &&
                m.Mutation == EntityMutationKind.Updated &&
                m.EntityKey == "id-2"),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task CreateAsync_PublishesCreatedMessage()
    {
        var repo = new Mock<ICorporationGroupRepository>();
        repo.Setup(r => r.AddAsync(It.IsAny<Model.CorporationGroup>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Model.CorporationGroup g, CancellationToken _) =>
            {
                g.Id = "assigned-id";
                return g;
            });
        var uow = new Mock<IUnitOfWork>();
        uow.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
        var publisher = CreatePublisherMock();
        var sut = new CorporationGroupOrchestrator(repo.Object, uow.Object, publisher.Object);

        var dto = new CorporationGroupCreateDto("CG-X", "New", "PL", 2000, 10m, false, DateTime.UtcNow);
        await sut.CreateAsync(dto);

        publisher.Verify(p => p.PublishAsync(
            It.Is<EntityMutationMessage>(m =>
                m.EntityType == EntityMutationEntityType.CorporationGroup &&
                m.Mutation == EntityMutationKind.Created &&
                m.EntityKey == "assigned-id"),
            It.IsAny<CancellationToken>()), Times.Once);
    }
}
