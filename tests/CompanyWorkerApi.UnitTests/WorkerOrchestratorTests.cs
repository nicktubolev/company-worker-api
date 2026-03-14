using CompanyWorkerApi.Model;
using CompanyWorkerApi.Orchestrator.Worker;
using Moq;
using Xunit;

namespace CompanyWorkerApi.UnitTests;

public class WorkerOrchestratorTests
{
    private static Model.Worker Worker(int id, int companyId = 1, string name = "Worker") => new()
    {
        Id = id,
        FullName = name,
        HireDate = new DateTime(2021, 1, 1),
        Position = "Dev",
        Salary = 5000m,
        CompanyId = companyId,
        Company = new Model.Company { Id = companyId, Name = "Co" }
    };

    [Fact]
    public async Task GetByIdAsync_WhenExists_ReturnsDto()
    {
        var entity = Worker(1);
        var workerRepo = new Mock<IWorkerRepository>();
        var companyRepo = new Mock<ICompanyRepository>();
        var unitOfWork = new Mock<IUnitOfWork>();
        unitOfWork.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
        workerRepo.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(entity);
        var sut = new WorkerOrchestrator(workerRepo.Object, companyRepo.Object, unitOfWork.Object);

        var result = await sut.GetByIdAsync(1);

        Assert.NotNull(result);
        Assert.Equal(1, result.Id);
        Assert.Equal("Worker", result.FullName);
    }

    [Fact]
    public async Task GetByIdAsync_WhenNotExists_ReturnsNull()
    {
        var workerRepo = new Mock<IWorkerRepository>();
        var companyRepo = new Mock<ICompanyRepository>();
        var unitOfWork = new Mock<IUnitOfWork>();
        workerRepo.Setup(r => r.GetByIdAsync(999, It.IsAny<CancellationToken>())).ReturnsAsync((Model.Worker?)null);
        var sut = new WorkerOrchestrator(workerRepo.Object, companyRepo.Object, unitOfWork.Object);

        var result = await sut.GetByIdAsync(999);

        Assert.Null(result);
    }

    [Fact]
    public async Task GetAllAsync_NormalizesPageAndPageSize_AndCallsRepo()
    {
        var workerRepo = new Mock<IWorkerRepository>();
        var companyRepo = new Mock<ICompanyRepository>();
        var unitOfWork = new Mock<IUnitOfWork>();
        workerRepo.Setup(r => r.CountAsync(It.IsAny<CancellationToken>())).ReturnsAsync(0);
        workerRepo.Setup(r => r.GetAllAsync(0, 10, It.IsAny<CancellationToken>())).ReturnsAsync(new List<Model.Worker>());
        var sut = new WorkerOrchestrator(workerRepo.Object, companyRepo.Object, unitOfWork.Object);

        var result = await sut.GetAllAsync(0, 200);

        Assert.NotNull(result);
        Assert.Equal(1, result.Page);
        Assert.Equal(10, result.PageSize);
        workerRepo.Verify(r => r.GetAllAsync(0, 10, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task CreateAsync_WhenCompanyExists_ReturnsDto()
    {
        var workerRepo = new Mock<IWorkerRepository>();
        var companyRepo = new Mock<ICompanyRepository>();
        workerRepo.Setup(r => r.CompanyExistsAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(true);
        workerRepo.Setup(r => r.AddAsync(It.IsAny<Model.Worker>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Model.Worker w, CancellationToken _) => { w.Id = 1; return w; });
        var createdWithName = Worker(1, 1, "Jane");
        createdWithName.HireDate = new DateTime(2022, 1, 1);
        createdWithName.Position = "Manager";
        createdWithName.Salary = 6000m;
        workerRepo.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(createdWithName);
        var unitOfWork = new Mock<IUnitOfWork>();
        unitOfWork.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
        var sut = new WorkerOrchestrator(workerRepo.Object, companyRepo.Object, unitOfWork.Object);
        var dto = new WorkerCreateDto("Jane", new DateTime(2022, 1, 1), "Manager", 6000m, 1);

        var result = await sut.CreateAsync(dto);

        Assert.NotNull(result);
        Assert.Equal(1, result.Id);
        Assert.Equal("Jane", result.FullName);
    }

    [Fact]
    public async Task CreateAsync_WhenCompanyNotExists_ReturnsNull()
    {
        var workerRepo = new Mock<IWorkerRepository>();
        var companyRepo = new Mock<ICompanyRepository>();
        workerRepo.Setup(r => r.CompanyExistsAsync(999, It.IsAny<CancellationToken>())).ReturnsAsync(false);
        var unitOfWork = new Mock<IUnitOfWork>();
        var sut = new WorkerOrchestrator(workerRepo.Object, companyRepo.Object, unitOfWork.Object);
        var dto = new WorkerCreateDto("Orphan", new DateTime(2022, 1, 1), "Dev", 1000m, 999);

        var result = await sut.CreateAsync(dto);

        Assert.Null(result);
        workerRepo.Verify(r => r.AddAsync(It.IsAny<Model.Worker>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task UpdateAsync_WhenExistsAndCompanyExists_ReturnsDto()
    {
        var entity = Worker(1);
        var workerRepo = new Mock<IWorkerRepository>();
        var companyRepo = new Mock<ICompanyRepository>();
        workerRepo.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(entity);
        workerRepo.Setup(r => r.CompanyExistsAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(true);
        var unitOfWork = new Mock<IUnitOfWork>();
        unitOfWork.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
        var sut = new WorkerOrchestrator(workerRepo.Object, companyRepo.Object, unitOfWork.Object);
        var dto = new WorkerUpdateDto("Updated", new DateTime(2021, 6, 1), "Senior", 7000m, 1);

        var result = await sut.UpdateAsync(1, dto);

        Assert.NotNull(result);
        Assert.Equal("Updated", result.FullName);
        Assert.Equal("Senior", result.Position);
        Assert.Equal(7000m, result.Salary);
    }

    [Fact]
    public async Task UpdateAsync_WhenWorkerNotExists_ReturnsNull()
    {
        var workerRepo = new Mock<IWorkerRepository>();
        var companyRepo = new Mock<ICompanyRepository>();
        workerRepo.Setup(r => r.GetByIdAsync(999, It.IsAny<CancellationToken>())).ReturnsAsync((Model.Worker?)null);
        var unitOfWork = new Mock<IUnitOfWork>();
        var sut = new WorkerOrchestrator(workerRepo.Object, companyRepo.Object, unitOfWork.Object);
        var dto = new WorkerUpdateDto("Any", new DateTime(2021, 1, 1), "Dev", 1000m, 1);

        var result = await sut.UpdateAsync(999, dto);

        Assert.Null(result);
    }

    [Fact]
    public async Task UpdateAsync_WhenCompanyNotExists_ReturnsNull()
    {
        var entity = Worker(1);
        var workerRepo = new Mock<IWorkerRepository>();
        var companyRepo = new Mock<ICompanyRepository>();
        workerRepo.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(entity);
        workerRepo.Setup(r => r.CompanyExistsAsync(999, It.IsAny<CancellationToken>())).ReturnsAsync(false);
        var unitOfWork = new Mock<IUnitOfWork>();
        var sut = new WorkerOrchestrator(workerRepo.Object, companyRepo.Object, unitOfWork.Object);
        var dto = new WorkerUpdateDto("Any", new DateTime(2021, 1, 1), "Dev", 1000m, 999);

        var result = await sut.UpdateAsync(1, dto);

        Assert.Null(result);
    }

    [Fact]
    public async Task DeleteAsync_WhenExists_ReturnsTrueAndCallsSoftDelete()
    {
        var workerRepo = new Mock<IWorkerRepository>();
        var companyRepo = new Mock<ICompanyRepository>();
        workerRepo.Setup(r => r.ExistsAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(true);
        workerRepo.Setup(r => r.SoftDeleteAsync(1, It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
        var unitOfWork = new Mock<IUnitOfWork>();
        unitOfWork.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
        var sut = new WorkerOrchestrator(workerRepo.Object, companyRepo.Object, unitOfWork.Object);

        var result = await sut.DeleteAsync(1);

        Assert.True(result);
        workerRepo.Verify(r => r.SoftDeleteAsync(1, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_WhenNotExists_ReturnsFalse()
    {
        var workerRepo = new Mock<IWorkerRepository>();
        var companyRepo = new Mock<ICompanyRepository>();
        workerRepo.Setup(r => r.ExistsAsync(999, It.IsAny<CancellationToken>())).ReturnsAsync(false);
        var unitOfWork = new Mock<IUnitOfWork>();
        var sut = new WorkerOrchestrator(workerRepo.Object, companyRepo.Object, unitOfWork.Object);

        var result = await sut.DeleteAsync(999);

        Assert.False(result);
        workerRepo.Verify(r => r.SoftDeleteAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Never);
    }
}
