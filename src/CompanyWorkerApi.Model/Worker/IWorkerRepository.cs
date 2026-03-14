namespace CompanyWorkerApi.Model;

public interface IWorkerRepository
{
    Task<Worker?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<IReadOnlyList<Worker>> GetAllAsync(int? skip = null, int? take = null, CancellationToken ct = default);
    Task<int> CountAsync(CancellationToken ct = default);
    Task<Worker> AddAsync(Worker entity, CancellationToken ct = default);
    void Update(Worker entity);
    Task SoftDeleteAsync(int id, CancellationToken ct = default);
    Task<bool> ExistsAsync(int id, CancellationToken ct = default);
    Task<bool> CompanyExistsAsync(int companyId, CancellationToken ct = default);
}
