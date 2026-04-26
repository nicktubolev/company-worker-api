namespace CompanyWorkerApi.Model;

public interface ICorporationGroupOrchestrator
{
    Task<CorporationGroupResponseDto> GetByIdAsync(string id, CancellationToken ct = default);
    Task<PagedResultDto<CorporationGroupResponseDto>> GetAllAsync(int page = 1, int pageSize = 10, CancellationToken ct = default);
    Task<CorporationGroupResponseDto> CreateAsync(CorporationGroupCreateDto dto, CancellationToken ct = default);
    Task<CorporationGroupResponseDto> UpdateAsync(string id, CorporationGroupUpdateDto dto, CancellationToken ct = default);
    Task DeleteAsync(string id, CancellationToken ct = default);
}
