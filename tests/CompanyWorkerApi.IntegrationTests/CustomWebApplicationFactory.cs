using CompanyWorkerApi.Api;
using CompanyWorkerApi.Dal;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace CompanyWorkerApi.IntegrationTests;

public class CustomWebApplicationFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices((context, services) =>
        {
            var descriptor = services.SingleOrDefault(
                d => d.ServiceType == typeof(DbContextOptions<AppDbContext>));
            if (descriptor != null)
                services.Remove(descriptor);

            var mongoDescriptor = services.SingleOrDefault(
                d => d.ServiceType == typeof(DbContextOptions<MongoDbContext>));
            if (mongoDescriptor != null)
                services.Remove(mongoDescriptor);

            new TestStartup(context.Configuration).ConfigureDatabase(services);
        });
    }

    protected override IHost CreateHost(IHostBuilder builder)
    {
        var host = base.CreateHost(builder);
        using var scope = host.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        db.Database.EnsureCreated();
        var mongoDb = scope.ServiceProvider.GetRequiredService<MongoDbContext>();
        mongoDb.Database.EnsureCreated();
        return host;
    }
}
