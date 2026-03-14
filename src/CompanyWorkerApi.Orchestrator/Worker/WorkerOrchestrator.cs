using CompanyWorkerApi.Model;
using CompanyWorkerApi.Dal;

namespace CompanyWorkerApi.Orchestrator.Worker;

public class WorkerOrchestrator : IWorkerOrchestrator
{
    private readonly IWorkerRepository _workerRepo;
    private readonly ICompanyRepository _companyRepo;
    private readonly IUnitOfWork _unitOfWork;

    public WorkerOrchestrator(IWorkerRepository workerRepo, ICompanyRepository companyRepo, IUnitOfWork unitOfWork)
    {
        _workerRepo = workerRepo;
        _companyRepo = companyRepo;
        _unitOfWork = unitOfWork;
    }

    public async Task<WorkerResponseDto?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var entity = await _workerRepo.GetByIdAsync(id, ct);
        return entity == null ? null : MapToResponse(entity);
    }

    public async Task<PagedResultDto<WorkerResponseDto>> GetAllAsync(int page = 1, int pageSize = 10, CancellationToken ct = default)
    {
        if (page < 1) page = 1;
        if (pageSize < 1 || pageSize > 100) pageSize = 10;
        // TODO: Use pagination helper (in next phase)
        var skip = (page - 1) * pageSize;
        var total = await _workerRepo.CountAsync(ct);
        var list = await _workerRepo.GetAllAsync(skip, pageSize, ct);
        var items = list.Select(MapToResponse).ToList();
        return new PagedResultDto<WorkerResponseDto>(items, total, page, pageSize);
    }

    public async Task<WorkerResponseDto?> CreateAsync(WorkerCreateDto dto, CancellationToken ct = default)
    {
        if (!await _workerRepo.CompanyExistsAsync(dto.CompanyId, ct)) return null;
        var entity = new Model.Worker
        {
            FullName = dto.FullName,
            HireDate = dto.HireDate,
            Position = dto.Position,
            Salary = dto.Salary,
            CompanyId = dto.CompanyId
        };
        entity = await _workerRepo.AddAsync(entity, ct);
        await _unitOfWork.SaveChangesAsync(ct);
        var created = await _workerRepo.GetByIdAsync(entity.Id, ct);
        return created == null ? null : MapToResponse(created);
    }

    public async Task<WorkerResponseDto?> UpdateAsync(int id, WorkerUpdateDto dto, CancellationToken ct = default)
    {
        var entity = await _workerRepo.GetByIdAsync(id, ct);
        if (entity == null) return null;
        if (!await _workerRepo.CompanyExistsAsync(dto.CompanyId, ct)) return null;
        entity.FullName = dto.FullName;
        entity.HireDate = dto.HireDate;
        entity.Position = dto.Position;
        entity.Salary = dto.Salary;
        entity.CompanyId = dto.CompanyId;
        _workerRepo.Update(entity);
        await _unitOfWork.SaveChangesAsync(ct);
        var updated = await _workerRepo.GetByIdAsync(id, ct);
        return updated == null ? null : MapToResponse(updated);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
    {
        if (!await _workerRepo.ExistsAsync(id, ct)) return false;
        await _workerRepo.SoftDeleteAsync(id, ct);
        await _unitOfWork.SaveChangesAsync(ct);
        return true;
    }

    private static WorkerResponseDto MapToResponse(Model.Worker e) =>
        new(e.Id, e.FullName, e.HireDate, e.Position, e.Salary, e.CompanyId, e.Company?.Name);
}
