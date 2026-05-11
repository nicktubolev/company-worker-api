using CompanyWorkerApi.Model;

namespace CompanyWorkerApi.Dal;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext? _sqlDb;
    private readonly MongoDbContext? _mongoDb;

    public UnitOfWork(AppDbContext sqlDb, MongoDbContext mongoDb)
    {
        _sqlDb = sqlDb;
        _mongoDb = mongoDb;
    }

    public async Task SaveChangesAsync(CancellationToken ct = default)
    {
        if (_sqlDb != null)
        {
            await _sqlDb.SaveChangesAsync(ct);
        }

        if (_mongoDb != null)
        {
            await _mongoDb.SaveChangesAsync(ct);
        }
    }
}
