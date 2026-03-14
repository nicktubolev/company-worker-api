using CompanyWorkerApi.Model;
using CompanyWorkerApi.Dal;
using CompanyWorkerApi.Orchestrator.Company;
using CompanyWorkerApi.Orchestrator.Worker;
using CompanyWorkerApi.Api.Exception;
using Microsoft.EntityFrameworkCore;

namespace CompanyWorkerApi.Api;

public class Startup
{
    private readonly IConfiguration _configuration;
    private readonly IWebHostEnvironment _environment;

    public Startup(IConfiguration configuration, IWebHostEnvironment environment)
    {
        _configuration = configuration;
        _environment = environment;
    }

    public void ConfigureServices(IServiceCollection services)
    {
        services.AddControllers();
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen();

        if (_environment.IsEnvironment("Testing"))
        {
            var testCs = _configuration.GetConnectionString("DefaultConnection") ?? "Data Source=integration_test.db";
            services.AddDbContext<AppDbContext>(options => options.UseSqlite(testCs));
        }
        else
        {
            var connectionString = _configuration.GetConnectionString("DefaultConnection")
                ?? Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection")
                ?? "Server=localhost;Database=companyworker;User Id=sa;Password=YourStrong@Passw0rd;TrustServerCertificate=True;";
            services.AddDbContext<AppDbContext>(options => options.UseSqlServer(connectionString));
        }

        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<ICompanyRepository, CompanyRepository>();
        services.AddScoped<IWorkerRepository, WorkerRepository>();
        services.AddScoped<ICompanyOrchestrator, CompanyOrchestrator>();
        services.AddScoped<IWorkerOrchestrator, WorkerOrchestrator>();
    }

    public void Configure(WebApplication app)
    {
        app.UseSwagger();
        app.UseSwaggerUI();

        app.UseMiddleware<GlobalExceptionMiddleware>();
        app.UseHttpsRedirection();
        app.UseAuthorization();
        app.MapControllers();
    }
}
