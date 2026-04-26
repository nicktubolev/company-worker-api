namespace CompanyWorkerApi.Model;

public interface ICorporationGroupRepository
{
    Task<CorporationGroup?> GetByIdAsync(string id, CancellationToken ct = default);
    Task<IReadOnlyList<CorporationGroup>> GetAllAsync(int? skip = null, int? take = null, CancellationToken ct = default);
    Task<int> CountAsync(CancellationToken ct = default);
    Task<CorporationGroup> AddAsync(CorporationGroup entity, CancellationToken ct = default);
    Task<bool> ExistsAsync(string id, CancellationToken ct = default);
    Task DeleteAsync(string id, CancellationToken ct = default);
    void Update(CorporationGroup entity);
}
