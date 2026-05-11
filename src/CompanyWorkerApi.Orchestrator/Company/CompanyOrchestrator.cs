using CompanyWorkerApi.Model;
using CompanyWorkerApi.Dal;
using CompanyWorkerApi.Platform.Messaging;

namespace CompanyWorkerApi.Orchestrator.Company;

public class CompanyOrchestrator : ICompanyOrchestrator
{
    private readonly ICompanyRepository _repo;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IEntityMutationPublisher _entityMutationPublisher;

    public CompanyOrchestrator(
        ICompanyRepository repo,
        IUnitOfWork unitOfWork,
        IEntityMutationPublisher entityMutationPublisher)
    {
        _repo = repo;
        _unitOfWork = unitOfWork;
        _entityMutationPublisher = entityMutationPublisher;
    }

    public async Task<CompanyResponseDto> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var entity = await _repo.GetByIdAsync(id, ct)
            ?? throw new EntityNotFound(nameof(Model.Company), id);
        return MapToResponse(entity);
    }

    public async Task<PagedResultDto<CompanyResponseDto>> GetAllAsync(int page = 1, int pageSize = 10, CancellationToken ct = default)
    {
        if (page < 1) page = 1;
        if (pageSize < 1 || pageSize > 100) pageSize = 10;
        var skip = (page - 1) * pageSize;
        var total = await _repo.CountAsync(ct);
        var list = await _repo.GetAllAsync(skip, pageSize, ct);
        var items = list.Select(MapToResponse).ToList();
        return new PagedResultDto<CompanyResponseDto>(items, total, page, pageSize);
    }

    public async Task<CompanyResponseDto> CreateAsync(CompanyCreateDto dto, CancellationToken ct = default)
    {
        var entity = new Model.Company
        {
            Name = dto.Name,
            FoundedAt = dto.FoundedAt,
            EmployeeCount = dto.EmployeeCount,
            IsActive = dto.IsActive
        };
        entity = await _repo.AddAsync(entity, ct);
        await _unitOfWork.SaveChangesAsync(ct);
        await _entityMutationPublisher.PublishAsync(
            new EntityMutationMessage(
                EntityMutationEntityType.Company,
                EntityMutationKind.Created,
                entity.Id.ToString(),
                DateTime.UtcNow),
            ct).ConfigureAwait(false);
        return MapToResponse(entity);
    }

    public async Task<CompanyResponseDto> UpdateAsync(int id, CompanyUpdateDto dto, CancellationToken ct = default)
    {
        var entity = await _repo.GetByIdAsync(id, ct)
            ?? throw new EntityNotFound(nameof(Model.Company), id);
        entity.Name = dto.Name;
        entity.FoundedAt = dto.FoundedAt;
        entity.EmployeeCount = dto.EmployeeCount;
        entity.IsActive = dto.IsActive;
        _repo.Update(entity);
        await _unitOfWork.SaveChangesAsync(ct);
        await _entityMutationPublisher.PublishAsync(
            new EntityMutationMessage(
                EntityMutationEntityType.Company,
                EntityMutationKind.Updated,
                entity.Id.ToString(),
                DateTime.UtcNow),
            ct).ConfigureAwait(false);
        return MapToResponse(entity);
    }

    public async Task DeleteAsync(int id, CancellationToken ct = default)
    {
        if (!await _repo.ExistsAsync(id, ct))
            throw new EntityNotFound(nameof(Model.Company), id);
        await _repo.SoftDeleteAsync(id, ct);
        await _unitOfWork.SaveChangesAsync(ct);
    }

    private static CompanyResponseDto MapToResponse(Model.Company e) =>
        new(e.Id, e.Name, e.FoundedAt, e.EmployeeCount, e.IsActive);
}
