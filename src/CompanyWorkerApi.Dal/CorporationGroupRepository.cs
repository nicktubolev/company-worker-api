using CompanyWorkerApi.Model;
using Microsoft.EntityFrameworkCore;

namespace CompanyWorkerApi.Dal;

public class CorporationGroupRepository(MongoDbContext db) : ICorporationGroupRepository
{
    public async Task<CorporationGroup?> GetByIdAsync(string id, CancellationToken ct = default) =>
        await db.CorporationGroups.AsNoTracking().FirstOrDefaultAsync(cg => cg.Id == id, ct);

    public async Task<IReadOnlyList<CorporationGroup>> GetAllAsync(int? skip = null, int? take = null, CancellationToken ct = default)
    {
        var query = db.CorporationGroups.AsNoTracking();
        if (skip.HasValue) query = query.Skip(skip.Value);
        if (take.HasValue) query = query.Take(take.Value);
        return await query.ToListAsync(ct);
    }

    public async Task<int> CountAsync(CancellationToken ct = default) =>
        await db.CorporationGroups.CountAsync(ct);

    public Task<CorporationGroup> AddAsync(CorporationGroup entity, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(entity.Id))
        {
            entity.Id = Guid.NewGuid().ToString("N");
        }

        db.CorporationGroups.Add(entity);
        return Task.FromResult(entity);
    }

    public async Task<bool> ExistsAsync(string id, CancellationToken ct = default) =>
        await db.CorporationGroups.AnyAsync(cg => cg.Id == id, ct);

    public async Task DeleteAsync(string id, CancellationToken ct = default)
    {
        var entity = await db.CorporationGroups.FirstOrDefaultAsync(cg => cg.Id == id, ct);
        if (entity != null)
        {
            db.CorporationGroups.Remove(entity);
        }
    }

    public void Update(CorporationGroup entity) => db.CorporationGroups.Update(entity);
}
