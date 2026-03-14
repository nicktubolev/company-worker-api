namespace CompanyWorkerApi.Model;

public interface ICompanyOrchestrator
{
    Task<CompanyResponseDto?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<PagedResultDto<CompanyResponseDto>> GetAllAsync(int page = 1, int pageSize = 10, CancellationToken ct = default);
    Task<CompanyResponseDto> CreateAsync(CompanyCreateDto dto, CancellationToken ct = default);
    Task<CompanyResponseDto?> UpdateAsync(int id, CompanyUpdateDto dto, CancellationToken ct = default);
    Task<bool> DeleteAsync(int id, CancellationToken ct = default);
}
