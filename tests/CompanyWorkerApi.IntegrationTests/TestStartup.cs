using CompanyWorkerApi.Api;
using CompanyWorkerApi.Dal;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Mongo2Go;
using MongoDB.EntityFrameworkCore.Extensions;

namespace CompanyWorkerApi.IntegrationTests;

public class TestStartup : Startup
{
    private static readonly MongoDbRunner MongoRunner = MongoDbRunner.Start(singleNodeReplSet: true);
    private static readonly string SqlDbName = $"TestSqlDb_{Guid.NewGuid():N}";
    private static readonly string MongoDbName = $"TestMongoDb_{Guid.NewGuid():N}";

    public TestStartup(IConfiguration configuration) : base(configuration) { }

    public override void ConfigureDatabase(IServiceCollection services)
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseInMemoryDatabase(SqlDbName));

        services.AddDbContext<MongoDbContext>(options =>
            options.UseMongoDB(MongoRunner.ConnectionString, MongoDbName));
    }
}
