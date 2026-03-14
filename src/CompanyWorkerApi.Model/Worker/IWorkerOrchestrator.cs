namespace CompanyWorkerApi.Model;

public interface IWorkerOrchestrator
{
    Task<WorkerResponseDto?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<PagedResultDto<WorkerResponseDto>> GetAllAsync(int page = 1, int pageSize = 10, CancellationToken ct = default);
    Task<WorkerResponseDto?> CreateAsync(WorkerCreateDto dto, CancellationToken ct = default);
    Task<WorkerResponseDto?> UpdateAsync(int id, WorkerUpdateDto dto, CancellationToken ct = default);
    Task<bool> DeleteAsync(int id, CancellationToken ct = default);
}
