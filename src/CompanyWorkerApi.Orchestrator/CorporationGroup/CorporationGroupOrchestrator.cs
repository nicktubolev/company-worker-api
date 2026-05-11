using CompanyWorkerApi.Model;
using CompanyWorkerApi.Platform.Messaging;

namespace CompanyWorkerApi.Orchestrator.CorporationGroup;

public class CorporationGroupOrchestrator(
    ICorporationGroupRepository repo,
    IUnitOfWork unitOfWork,
    IEntityMutationPublisher entityMutationPublisher) : ICorporationGroupOrchestrator
{
    public async Task<CorporationGroupResponseDto> GetByIdAsync(string id, CancellationToken ct = default)
    {
        var entity = await repo.GetByIdAsync(id, ct)
            ?? throw new EntityNotFound(nameof(Model.CorporationGroup), id);
        return MapToResponse(entity);
    }

    public async Task<PagedResultDto<CorporationGroupResponseDto>> GetAllAsync(int page = 1, int pageSize = 10, CancellationToken ct = default)
    {
        if (page < 1) page = 1;
        if (pageSize < 1 || pageSize > 100) pageSize = 10;

        var skip = (page - 1) * pageSize;
        var total = await repo.CountAsync(ct);
        var list = await repo.GetAllAsync(skip, pageSize, ct);
        var items = list.Select(MapToResponse).ToList();
        return new PagedResultDto<CorporationGroupResponseDto>(items, total, page, pageSize);
    }

    public async Task<CorporationGroupResponseDto> CreateAsync(CorporationGroupCreateDto dto, CancellationToken ct = default)
    {
        var entity = new Model.CorporationGroup
        {
            GroupCode = dto.GroupCode,
            Name = dto.Name,
            HeadquartersCountry = dto.HeadquartersCountry,
            FoundedYear = dto.FoundedYear,
            AnnualRevenueMlnUsd = dto.AnnualRevenueMlnUsd,
            IsPublic = dto.IsPublic,
            LastAuditAt = dto.LastAuditAt
        };

        entity = await repo.AddAsync(entity, ct);
        await unitOfWork.SaveChangesAsync(ct);
        await entityMutationPublisher.PublishAsync(
            new EntityMutationMessage(
                EntityMutationEntityType.CorporationGroup,
                EntityMutationKind.Created,
                entity.Id,
                DateTime.UtcNow),
            ct).ConfigureAwait(false);
        return MapToResponse(entity);
    }

    public async Task<CorporationGroupResponseDto> UpdateAsync(string id, CorporationGroupUpdateDto dto, CancellationToken ct = default)
    {
        var entity = await repo.GetByIdAsync(id, ct)
            ?? throw new EntityNotFound(nameof(Model.CorporationGroup), id);

        entity.GroupCode = dto.GroupCode;
        entity.Name = dto.Name;
        entity.HeadquartersCountry = dto.HeadquartersCountry;
        entity.FoundedYear = dto.FoundedYear;
        entity.AnnualRevenueMlnUsd = dto.AnnualRevenueMlnUsd;
        entity.IsPublic = dto.IsPublic;
        entity.LastAuditAt = dto.LastAuditAt;

        repo.Update(entity);
        await unitOfWork.SaveChangesAsync(ct);
        await entityMutationPublisher.PublishAsync(
            new EntityMutationMessage(
                EntityMutationEntityType.CorporationGroup,
                EntityMutationKind.Updated,
                entity.Id,
                DateTime.UtcNow),
            ct).ConfigureAwait(false);
        return MapToResponse(entity);
    }

    public async Task DeleteAsync(string id, CancellationToken ct = default)
    {
        if (!await repo.ExistsAsync(id, ct))
        {
            throw new EntityNotFound(nameof(Model.CorporationGroup), id);
        }

        await repo.DeleteAsync(id, ct);
        await unitOfWork.SaveChangesAsync(ct);
    }

    private static CorporationGroupResponseDto MapToResponse(Model.CorporationGroup entity) =>
        new(
            entity.Id,
            entity.GroupCode,
            entity.Name,
            entity.HeadquartersCountry,
            entity.FoundedYear,
            entity.AnnualRevenueMlnUsd,
            entity.IsPublic,
            entity.LastAuditAt
        );
}
