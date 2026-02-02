using System.Reflection;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using OutletRentalCars.Domain.Entities;
using OutletRentalCars.Infrastructure.Persistence.MySQL;

namespace OutletRentalCars.Infrastructure.Seeding;

public class MySqlSeeder(
    ApplicationDbContext context,
    ILogger<MySqlSeeder> logger) : IDataSeeder
{
    private readonly ApplicationDbContext _context = context;
    private readonly ILogger<MySqlSeeder> _logger = logger;

    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Starting MySQL seeding...");
            await _context.Database.MigrateAsync(cancellationToken);
            await SeedVehicles(cancellationToken);
            _logger.LogInformation("MySQL seeding completed successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error seeding MySQL");
            throw;
        }
    }

    private async Task SeedVehicles(CancellationToken cancellationToken)
    {
        int count = await _context.Vehicles.CountAsync(cancellationToken);
        if (count > 0)
        {
            _logger.LogInformation("Vehicles already exist, skipping seed");
            return;
        }

        Guid marketId = SeedIds.Markets.US;

        List<Vehicle> vehicles =
        [
            CreateVehicleWithId(SeedIds.Vehicles.Vehicle1, "ABC123", SeedIds.VehicleTypes.Economy, SeedIds.Locations.JfkAirport, marketId),
            CreateVehicleWithId(SeedIds.Vehicles.Vehicle2, "DEF456", SeedIds.VehicleTypes.Compact, SeedIds.Locations.LaGuardiaAirport, marketId),
            CreateVehicleWithId(SeedIds.Vehicles.Vehicle3, "GHI789", SeedIds.VehicleTypes.Intermediate, SeedIds.Locations.ManhattanDowntown, marketId),
            CreateVehicleWithId(SeedIds.Vehicles.Vehicle4, "JKL012", SeedIds.VehicleTypes.Standard, SeedIds.Locations.LaxAirport, marketId),
            CreateVehicleWithId(SeedIds.Vehicles.Vehicle5, "MNO345", SeedIds.VehicleTypes.FullSize, SeedIds.Locations.Hollywood, marketId),
            CreateVehicleWithId(SeedIds.Vehicles.Vehicle6, "PQR678", SeedIds.VehicleTypes.Premium, SeedIds.Locations.MiamiAirport, marketId),
            CreateVehicleWithId(SeedIds.Vehicles.Vehicle7, "STU901", SeedIds.VehicleTypes.Luxury, SeedIds.Locations.SouthBeach, marketId),
            CreateVehicleWithId(SeedIds.Vehicles.Vehicle8, "VWX234", SeedIds.VehicleTypes.Suv, SeedIds.Locations.JfkAirport, marketId),
            CreateVehicleWithId(SeedIds.Vehicles.Vehicle9, "YZA567", SeedIds.VehicleTypes.Minivan, SeedIds.Locations.LaxAirport, marketId),
            CreateVehicleWithId(SeedIds.Vehicles.Vehicle10, "BCD890", SeedIds.VehicleTypes.Convertible, SeedIds.Locations.MiamiAirport, marketId)
        ];

        await _context.Vehicles.AddRangeAsync(vehicles, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("Seeded {Count} vehicles", vehicles.Count);
    }

    private static Vehicle CreateVehicleWithId(Guid id, string licensePlate, Guid vehicleTypeId, Guid locationId, Guid marketId)
    {
        Vehicle vehicle = Vehicle.Create(licensePlate, vehicleTypeId, locationId, [marketId]);
        PropertyInfo? idProperty = typeof(Vehicle).GetProperty("Id", BindingFlags.Public | BindingFlags.Instance);
        idProperty?.SetValue(vehicle, id);
        return vehicle;
    }
}
