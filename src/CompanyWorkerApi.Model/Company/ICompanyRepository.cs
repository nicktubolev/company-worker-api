namespace CompanyWorkerApi.Model;

public interface ICompanyRepository
{
    Task<Company?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<IReadOnlyList<Company>> GetAllAsync(int? skip = null, int? take = null, CancellationToken ct = default);
    Task<int> CountAsync(CancellationToken ct = default);
    Task<Company> AddAsync(Company entity, CancellationToken ct = default);
    void Update(Company entity);
    Task SoftDeleteAsync(int id, CancellationToken ct = default);
    Task<bool> ExistsAsync(int id, CancellationToken ct = default);
}
