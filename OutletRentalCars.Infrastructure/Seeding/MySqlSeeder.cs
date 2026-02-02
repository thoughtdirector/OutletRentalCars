using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using OutletRentalCars.Domain.Entities;
using OutletRentalCars.Domain.Enums;
using OutletRentalCars.Domain.Interfaces;
using OutletRentalCars.Domain.ValueObjects;
using OutletRentalCars.Infrastructure.Persistence.MySQL;
namespace OutletRentalCars.Infrastructure.Seeding;
public class MySqlSeeder(
    ApplicationDbContext context,
    ILocationRepository locationRepository,
    IVehicleTypeRepository vehicleTypeRepository,
    ILogger<MySqlSeeder> logger) : IDataSeeder
{
    private readonly ApplicationDbContext _context = context;
    private readonly ILocationRepository _locationRepository = locationRepository;
    private readonly IVehicleTypeRepository _vehicleTypeRepository = vehicleTypeRepository;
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
        List<Location> locations = (await _locationRepository.GetAllAsync(cancellationToken)).ToList();
        if (locations.Count == 0)
        {
            _logger.LogWarning("No locations found, cannot seed vehicles");
            return;
        }
        List<VehicleType> vehicleTypes = (await _vehicleTypeRepository.GetAllAsync(cancellationToken)).ToList();
        if (vehicleTypes.Count == 0)
        {
            _logger.LogWarning("No vehicle types found, cannot seed vehicles");
            return;
        }
        Location firstLocation = locations[0];
        Guid marketId = firstLocation.MarketId;
        List<Vehicle> vehicles = [];
        string[] licensePlates = ["ABC123", "DEF456", "GHI789", "JKL012", "MNO345", "PQR678", "STU901", "VWX234", "YZA567", "BCD890"];
        for (int i = 0; i < licensePlates.Length && i < vehicleTypes.Count; i++)
        {
            VehicleType vehicleType = vehicleTypes[i % vehicleTypes.Count];
            Location location = locations[i % locations.Count];
            Vehicle vehicle = Vehicle.Create(
                licensePlates[i],
                vehicleType.Id,
                location.Id,
                [marketId]);
            vehicles.Add(vehicle);
        }
        await _context.Vehicles.AddRangeAsync(vehicles, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("Seeded {Count} vehicles", vehicles.Count);
    }
}
