using CompanyWorkerApi.Model;
using Microsoft.EntityFrameworkCore;

namespace CompanyWorkerApi.Dal;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Company> Companies => Set<Company>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Company>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).HasMaxLength(200);
            entity.Property(e => e.EmployeeCount).HasDefaultValue(0);
            entity.HasQueryFilter(e => !e.IsDeleted);
        });
    }
}
