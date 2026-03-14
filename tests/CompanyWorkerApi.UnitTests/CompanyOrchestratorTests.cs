using CompanyWorkerApi.Model;
using CompanyWorkerApi.Orchestrator.Company;
using Moq;
using Xunit;

namespace CompanyWorkerApi.UnitTests;

public class CompanyOrchestratorTests
{
    private static Model.Company Company(int id, string name = "Co") => new()
    {
        Id = id,
        Name = name,
        FoundedAt = new DateTime(2020, 1, 1),
        EmployeeCount = 10,
        IsActive = true
    };

    [Fact]
    public async Task GetByIdAsync_WhenExists_ReturnsDto()
    {
        var entity = Company(1);
        var repo = new Mock<ICompanyRepository>();
        repo.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(entity);
        var unitOfWork = new Mock<IUnitOfWork>();
        var sut = new CompanyOrchestrator(repo.Object, unitOfWork.Object);

        var result = await sut.GetByIdAsync(1);

        Assert.NotNull(result);
        Assert.Equal(1, result.Id);
        Assert.Equal("Co", result.Name);
    }

    [Fact]
    public async Task GetByIdAsync_WhenNotExists_ReturnsNull()
    {
        var repo = new Mock<ICompanyRepository>();
        repo.Setup(r => r.GetByIdAsync(999, It.IsAny<CancellationToken>())).ReturnsAsync((Model.Company?)null);
        var unitOfWork = new Mock<IUnitOfWork>();
        var sut = new CompanyOrchestrator(repo.Object, unitOfWork.Object);

        var result = await sut.GetByIdAsync(999);

        Assert.Null(result);
    }

    [Fact]
    public async Task GetAllAsync_NormalizesPageAndPageSize_AndCallsRepo()
    {
        var repo = new Mock<ICompanyRepository>();
        repo.Setup(r => r.CountAsync(It.IsAny<CancellationToken>())).ReturnsAsync(0);
        repo.Setup(r => r.GetAllAsync(0, 10, It.IsAny<CancellationToken>())).ReturnsAsync(new List<Model.Company>());
        var unitOfWork = new Mock<IUnitOfWork>();
        var sut = new CompanyOrchestrator(repo.Object, unitOfWork.Object);

        var result = await sut.GetAllAsync(0, 200);

        Assert.NotNull(result);
        Assert.Equal(1, result.Page);
        Assert.Equal(10, result.PageSize);
        repo.Verify(r => r.GetAllAsync(0, 10, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task CreateAsync_ReturnsDtoWithId()
    {
        var added = Company(1);
        var repo = new Mock<ICompanyRepository>();
        repo.Setup(r => r.AddAsync(It.IsAny<Model.Company>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Model.Company c, CancellationToken _) => { c.Id = 1; return c; });
        var unitOfWork = new Mock<IUnitOfWork>();
        unitOfWork.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
        var sut = new CompanyOrchestrator(repo.Object, unitOfWork.Object);
        var dto = new CompanyCreateDto("New", new DateTime(2020, 1, 1), 5, true);

        var result = await sut.CreateAsync(dto);

        Assert.NotNull(result);
        Assert.Equal(1, result.Id);
        Assert.Equal("New", result.Name);
    }

    [Fact]
    public async Task UpdateAsync_WhenExists_ReturnsDto()
    {
        var entity = Company(1);
        var repo = new Mock<ICompanyRepository>();
        repo.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(entity);
        var unitOfWork = new Mock<IUnitOfWork>();
        unitOfWork.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
        var sut = new CompanyOrchestrator(repo.Object, unitOfWork.Object);
        var dto = new CompanyUpdateDto("Updated", new DateTime(2021, 1, 1), 20, false);

        var result = await sut.UpdateAsync(1, dto);

        Assert.NotNull(result);
        Assert.Equal("Updated", result.Name);
        Assert.Equal(20, result.EmployeeCount);
        Assert.False(result.IsActive);
    }

    [Fact]
    public async Task UpdateAsync_WhenNotExists_ReturnsNull()
    {
        var repo = new Mock<ICompanyRepository>();
        repo.Setup(r => r.GetByIdAsync(999, It.IsAny<CancellationToken>())).ReturnsAsync((Model.Company?)null);
        var unitOfWork = new Mock<IUnitOfWork>();
        var sut = new CompanyOrchestrator(repo.Object, unitOfWork.Object);
        var dto = new CompanyUpdateDto("Any", new DateTime(2020, 1, 1), 0, true);

        var result = await sut.UpdateAsync(999, dto);

        Assert.Null(result);
    }

    [Fact]
    public async Task DeleteAsync_WhenExists_ReturnsTrueAndCallsSoftDelete()
    {
        var repo = new Mock<ICompanyRepository>();
        repo.Setup(r => r.ExistsAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(true);
        repo.Setup(r => r.SoftDeleteAsync(1, It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
        var unitOfWork = new Mock<IUnitOfWork>();
        unitOfWork.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
        var sut = new CompanyOrchestrator(repo.Object, unitOfWork.Object);

        var result = await sut.DeleteAsync(1);

        Assert.True(result);
        repo.Verify(r => r.SoftDeleteAsync(1, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_WhenNotExists_ReturnsFalse()
    {
        var repo = new Mock<ICompanyRepository>();
        repo.Setup(r => r.ExistsAsync(999, It.IsAny<CancellationToken>())).ReturnsAsync(false);
        var unitOfWork = new Mock<IUnitOfWork>();
        var sut = new CompanyOrchestrator(repo.Object, unitOfWork.Object);

        var result = await sut.DeleteAsync(999);

        Assert.False(result);
        repo.Verify(r => r.SoftDeleteAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Never);
    }
}
