using CompanyWorkerApi.Model;
using Microsoft.EntityFrameworkCore;

namespace CompanyWorkerApi.Dal;

public class WorkerRepository : IWorkerRepository
{
    private readonly AppDbContext _db;

    public WorkerRepository(AppDbContext db) => _db = db;

    public async Task<Worker?> GetByIdAsync(int id, CancellationToken ct = default) =>
        await _db.Workers.Include(w => w.Company).FirstOrDefaultAsync(w => w.Id == id, ct);

    public async Task<IReadOnlyList<Worker>> GetAllAsync(int? skip = null, int? take = null, CancellationToken ct = default)
    {
        IQueryable<Worker> query = _db.Workers.AsNoTracking().Include(w => w.Company);
        if (skip.HasValue) query = query.Skip(skip.Value);
        if (take.HasValue) query = query.Take(take.Value);
        return await query.ToListAsync(ct);
    }

    public async Task<int> CountAsync(CancellationToken ct = default) =>
        await _db.Workers.CountAsync(ct);

    public Task<Worker> AddAsync(Worker entity, CancellationToken ct = default)
    {
        _db.Workers.Add(entity);
        return Task.FromResult(entity);
    }

    public void Update(Worker entity) => _db.Workers.Update(entity);

    public async Task SoftDeleteAsync(int id, CancellationToken ct = default)
    {
        var entity = await _db.Workers.IgnoreQueryFilters().FirstOrDefaultAsync(w => w.Id == id, ct);
        if (entity != null)
        {
            entity.IsDeleted = true;
            entity.DeletedAt = DateTime.UtcNow;
            _db.Workers.Update(entity);
        }
    }

    public async Task<bool> ExistsAsync(int id, CancellationToken ct = default) =>
        await _db.Workers.IgnoreQueryFilters().AnyAsync(w => w.Id == id, ct);

    public async Task<bool> CompanyExistsAsync(int companyId, CancellationToken ct = default) =>
        await _db.Companies.AnyAsync(c => c.Id == companyId, ct);
}
