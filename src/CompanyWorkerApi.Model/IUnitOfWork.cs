namespace CompanyWorkerApi.Model;

public interface IUnitOfWork
{
    Task SaveChangesAsync(CancellationToken ct = default);
}
