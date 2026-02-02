using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OutletRentalCars.Domain.Interfaces;
using OutletRentalCars.Framework.Events;
using OutletRentalCars.Infrastructure.EventBus;
using OutletRentalCars.Infrastructure.Persistence.MongoDB;
using OutletRentalCars.Infrastructure.Persistence.MongoDB.Configurations;
using OutletRentalCars.Infrastructure.Persistence.MySQL;
using OutletRentalCars.Infrastructure.Persistence.MySQL.Repositories;
using OutletRentalCars.Infrastructure.Seeding;
namespace OutletRentalCars.Infrastructure;
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddMySQL(configuration);
        services.AddMongoDb(configuration);
        services.AddRabbitMq(configuration);
        services.AddRepositories();
        services.AddSeeders();
        return services;
    }
    private static IServiceCollection AddMySQL(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("MySQL");
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseMySql(
                connectionString,
                ServerVersion.AutoDetect(connectionString),
                mySqlOptions =>
                {
                    mySqlOptions.EnableRetryOnFailure(
                        maxRetryCount: 3,
                        maxRetryDelay: TimeSpan.FromSeconds(5),
                        errorNumbersToAdd: null);
                }));
        return services;
    }
    private static IServiceCollection AddMongoDb(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<MongoDbSettings>(options =>
        {
            var mongoSection = configuration.GetSection("MongoDbSettings");
            options.ConnectionString = mongoSection["ConnectionString"] ?? "mongodb://localhost:27017";
            options.DatabaseName = mongoSection["DatabaseName"] ?? "OutletRentalCars";
            options.MarketsCollection = mongoSection["MarketsCollection"] ?? "Markets";
            options.LocationsCollection = mongoSection["LocationsCollection"] ?? "Locations";
            options.VehicleTypesCollection = mongoSection["VehicleTypesCollection"] ?? "VehicleTypes";
        });
        services.AddSingleton<MongoDbContext>();
        return services;
    }
    private static IServiceCollection AddRabbitMq(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddMassTransit(x =>
        {
            x.UsingRabbitMq((context, cfg) =>
            {
                cfg.Host(configuration["RabbitMQ:Host"] ?? "localhost", "/", h =>
                {
                    h.Username(configuration["RabbitMQ:Username"] ?? "guest");
                    h.Password(configuration["RabbitMQ:Password"] ?? "guest");
                });
                cfg.ConfigureEndpoints(context);
            });
        });
        services.AddScoped<IIntegrationEventPublisher, RabbitMqEventPublisher>();
        return services;
    }
    private static IServiceCollection AddRepositories(this IServiceCollection services)
    {
        services.AddScoped<IVehicleRepository, VehicleRepository>();
        services.AddScoped<IReservationRepository, ReservationRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IMarketRepository, Persistence.MongoDB.Repositories.MarketRepository>();
        services.AddScoped<ILocationRepository, Persistence.MongoDB.Repositories.LocationRepository>();
        services.AddScoped<IVehicleTypeRepository, Persistence.MongoDB.Repositories.VehicleTypeRepository>();
        return services;
    }
    private static IServiceCollection AddSeeders(this IServiceCollection services)
    {
        services.AddScoped<MongoDbSeeder>();
        services.AddScoped<MySqlSeeder>();
        return services;
    }
}