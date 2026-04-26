using CompanyWorkerApi.Model;
using Microsoft.EntityFrameworkCore;
using MongoDB.EntityFrameworkCore.Extensions;

namespace CompanyWorkerApi.Dal;

public class MongoDbContext(DbContextOptions<MongoDbContext> options) : DbContext(options)
{
    public virtual DbSet<CorporationGroup> CorporationGroups { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CorporationGroup>().ToCollection("CorporationGroups");
        modelBuilder.Entity<CorporationGroup>().HasKey(cg => cg.Id);
        modelBuilder.Entity<CorporationGroup>().Property(cg => cg.GroupCode).IsRequired();
        modelBuilder.Entity<CorporationGroup>().Property(cg => cg.Name).IsRequired();
        modelBuilder.Entity<CorporationGroup>().Property(cg => cg.HeadquartersCountry).IsRequired();
    }
}
