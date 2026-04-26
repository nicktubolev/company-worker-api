using CompanyWorkerApi.Model;
using CompanyWorkerApi.Dal;
using CompanyWorkerApi.Orchestrator.Company;
using CompanyWorkerApi.Orchestrator.CorporationGroup;
using CompanyWorkerApi.Api.Exception;
using Microsoft.EntityFrameworkCore;
using MongoDB.EntityFrameworkCore.Extensions;

namespace CompanyWorkerApi.Api;

public class Startup
{
    protected readonly IConfiguration Configuration;

    public Startup(IConfiguration configuration)
    {
        Configuration = configuration;
    }

    public void ConfigureServices(IServiceCollection services)
    {
        services.AddControllers();
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen();

        ConfigureDatabase(services);

        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<ICompanyRepository, CompanyRepository>();
        services.AddScoped<ICompanyOrchestrator, CompanyOrchestrator>();
        services.AddScoped<ICorporationGroupRepository, CorporationGroupRepository>();
        services.AddScoped<ICorporationGroupOrchestrator, CorporationGroupOrchestrator>();
    }

    public virtual void ConfigureDatabase(IServiceCollection services)
    {
        var connectionString = Configuration.GetConnectionString("DefaultConnection")
            ?? Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' is not configured.");

        var mongoConnection = Configuration.GetConnectionString("MongoConnection")
            ?? Environment.GetEnvironmentVariable("ConnectionStrings__MongoConnection")
            ?? throw new InvalidOperationException("Connection string 'MongoConnection' is not configured.");

        var mongoDbName = Configuration.GetValue<string>("MongoDbName")
            ?? Environment.GetEnvironmentVariable("MongoDbName")
            ?? throw new InvalidOperationException("'MongoDbName' is not configured.");

        services.AddDbContext<AppDbContext>(options => options.UseSqlServer(connectionString));
        services.AddDbContext<MongoDbContext>(options => options.UseMongoDB(mongoConnection, mongoDbName));
    }

    public void Configure(IApplicationBuilder app)
    {
        app.UseSwagger();
        app.UseSwaggerUI();

        app.UseMiddleware<GlobalExceptionMiddleware>();
        app.UseHttpsRedirection();
        app.UseRouting();
        app.UseAuthorization();
        app.UseEndpoints(endpoints => endpoints.MapControllers());
    }
}
