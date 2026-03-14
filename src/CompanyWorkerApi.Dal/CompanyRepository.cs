using CompanyWorkerApi.Model;
using Microsoft.EntityFrameworkCore;

namespace CompanyWorkerApi.Dal;

public class CompanyRepository : ICompanyRepository
{
    private readonly AppDbContext _db;

    public CompanyRepository(AppDbContext db) => _db = db;

    public async Task<Company?> GetByIdAsync(int id, CancellationToken ct = default) =>
        await _db.Companies.FirstOrDefaultAsync(c => c.Id == id, ct);

    public async Task<IReadOnlyList<Company>> GetAllAsync(int? skip = null, int? take = null, CancellationToken ct = default)
    {
        var query = _db.Companies.AsNoTracking();
        if (skip.HasValue) query = query.Skip(skip.Value);
        if (take.HasValue) query = query.Take(take.Value);
        return await query.ToListAsync(ct);
    }

    public async Task<int> CountAsync(CancellationToken ct = default) =>
        await _db.Companies.CountAsync(ct);

    public Task<Company> AddAsync(Company entity, CancellationToken ct = default)
    {
        _db.Companies.Add(entity);
        return Task.FromResult(entity);
    }

    public void Update(Company entity) => _db.Companies.Update(entity);

    public async Task SoftDeleteAsync(int id, CancellationToken ct = default)
    {
        var entity = await _db.Companies.IgnoreQueryFilters().FirstOrDefaultAsync(c => c.Id == id, ct);
        if (entity != null)
        {
            entity.IsDeleted = true;
            entity.DeletedAt = DateTime.UtcNow;
            _db.Companies.Update(entity);
        }
    }

    public async Task<bool> ExistsAsync(int id, CancellationToken ct = default) =>
        await _db.Companies.IgnoreQueryFilters().AnyAsync(c => c.Id == id, ct);
}
