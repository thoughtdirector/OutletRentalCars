using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using OutletRentalCars.API;
using OutletRentalCars.Infrastructure.Persistence.MySQL;
using Microsoft.EntityFrameworkCore;
using Testcontainers.MySql;
using Testcontainers.MongoDb;
using MongoDB.Driver;
namespace OutletRentalCars.IntegrationTests;
public class CustomWebApplicationFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private readonly MySqlContainer _mySqlContainer = new MySqlBuilder()
        .WithImage("mysql:8.0")
        .WithDatabase("outletrentalcars_test")
        .WithUsername("root")
        .WithPassword("testpassword")
        .Build();
    private readonly MongoDbContainer _mongoDbContainer = new MongoDbBuilder()
        .WithImage("mongo:7.0")
        .Build();
    public async Task InitializeAsync()
    {
        await _mySqlContainer.StartAsync();
        await _mongoDbContainer.StartAsync();
    }
    public new async Task DisposeAsync()
    {
        await _mySqlContainer.DisposeAsync();
        await _mongoDbContainer.DisposeAsync();
    }
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureAppConfiguration((context, config) =>
        {
            config.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:MySQL"] = _mySqlContainer.GetConnectionString(),
                ["MongoDbSettings:ConnectionString"] = _mongoDbContainer.GetConnectionString(),
                ["MongoDbSettings:DatabaseName"] = "OutletRentalCars_Test"
            });
        });
        builder.ConfigureServices(services =>
        {
            services.RemoveAll<DbContextOptions<ApplicationDbContext>>();
            services.AddDbContext<ApplicationDbContext>(options =>
            {
                options.UseMySql(
                    _mySqlContainer.GetConnectionString(),
                    ServerVersion.AutoDetect(_mySqlContainer.GetConnectionString()),
                    mySqlOptions => mySqlOptions.EnableRetryOnFailure());
            });
            ServiceProvider sp = services.BuildServiceProvider();
            using IServiceScope scope = sp.CreateScope();
            IServiceProvider scopedServices = scope.ServiceProvider;
            ApplicationDbContext db = scopedServices.GetRequiredService<ApplicationDbContext>();
            db.Database.EnsureCreated();
        });
    }
}
