using Microsoft.Extensions.Logging;
using MongoDB.Driver;
using OutletRentalCars.Domain.Entities;
using OutletRentalCars.Domain.Enums;
using OutletRentalCars.Domain.ValueObjects;
using OutletRentalCars.Infrastructure.Persistence.MongoDB;
namespace OutletRentalCars.Infrastructure.Seeding;
public class MongoDbSeeder(
    MongoDbContext context,
    ILogger<MongoDbSeeder> logger) : IDataSeeder
{
    private readonly MongoDbContext _context = context;
    private readonly ILogger<MongoDbSeeder> _logger = logger;
    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Starting MongoDB seeding...");
            await SeedMarkets(cancellationToken);
            await SeedLocations(cancellationToken);
            await SeedVehicleTypes(cancellationToken);
            _logger.LogInformation("MongoDB seeding completed successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error seeding MongoDB");
            throw;
        }
    }
    private async Task SeedMarkets(CancellationToken cancellationToken)
    {
        long count = await _context.Markets.CountDocumentsAsync(FilterDefinition<Market>.Empty, cancellationToken: cancellationToken);
        if (count > 0)
        {
            _logger.LogInformation("Markets already exist, skipping seed");
            return;
        }
        List<Market> markets =
        [
            Market.Create("US", "United States", "USD"),
            Market.Create("CA", "Canada", "CAD"),
            Market.Create("MX", "Mexico", "MXN")
        ];
        await _context.Markets.InsertManyAsync(markets, cancellationToken: cancellationToken);
        _logger.LogInformation("Seeded {Count} markets", markets.Count);
    }
    private async Task SeedLocations(CancellationToken cancellationToken)
    {
        long count = await _context.Locations.CountDocumentsAsync(FilterDefinition<Location>.Empty, cancellationToken: cancellationToken);
        if (count > 0)
        {
            _logger.LogInformation("Locations already exist, skipping seed");
            return;
        }
        List<Market> markets = await _context.Markets.Find(FilterDefinition<Market>.Empty).ToListAsync(cancellationToken);
        if (markets.Count == 0)
        {
            _logger.LogWarning("No markets found, cannot seed locations");
            return;
        }
        Market usMarket = markets.FirstOrDefault(m => m.CountryCode == "US") ?? markets[0];
        List<Location> locations =
        [
            Location.Create("JFK Airport", "Queens, NY 11430", usMarket.Id, new Coordinates(40.6413m, -73.7781m)),
            Location.Create("LaGuardia Airport", "Queens, NY 11371", usMarket.Id, new Coordinates(40.7769m, -73.8740m)),
            Location.Create("Manhattan Downtown", "100 Wall St, New York, NY 10005", usMarket.Id, new Coordinates(40.7074m, -74.0113m)),
            Location.Create("LAX Airport", "1 World Way, Los Angeles, CA 90045", usMarket.Id, new Coordinates(33.9425m, -118.4081m)),
            Location.Create("Hollywood", "6801 Hollywood Blvd, Los Angeles, CA 90028", usMarket.Id, new Coordinates(34.0928m, -118.3287m)),
            Location.Create("Miami Airport", "2100 NW 42nd Ave, Miami, FL 33142", usMarket.Id, new Coordinates(25.7959m, -80.2870m)),
            Location.Create("South Beach", "1001 Ocean Dr, Miami Beach, FL 33139", usMarket.Id, new Coordinates(25.7907m, -80.1300m))
        ];
        await _context.Locations.InsertManyAsync(locations, cancellationToken: cancellationToken);
        _logger.LogInformation("Seeded {Count} locations", locations.Count);
    }
    private async Task SeedVehicleTypes(CancellationToken cancellationToken)
    {
        long count = await _context.VehicleTypes.CountDocumentsAsync(FilterDefinition<VehicleType>.Empty, cancellationToken: cancellationToken);
        if (count > 0)
        {
            _logger.LogInformation("Vehicle types already exist, skipping seed");
            return;
        }
        List<VehicleType> vehicleTypes =
        [
            VehicleType.Create("Economy", "Economy", 4, 4, TransmissionType.Automatic, 29.99m),
            VehicleType.Create("Compact", "Economy", 5, 4, TransmissionType.Automatic, 34.99m),
            VehicleType.Create("Intermediate", "Standard", 5, 4, TransmissionType.Automatic, 39.99m),
            VehicleType.Create("Standard", "Standard", 5, 4, TransmissionType.Automatic, 44.99m),
            VehicleType.Create("Full Size", "Standard", 5, 4, TransmissionType.Automatic, 49.99m),
            VehicleType.Create("Premium", "Premium", 5, 4, TransmissionType.Automatic, 59.99m),
            VehicleType.Create("Luxury", "Premium", 5, 4, TransmissionType.Automatic, 79.99m),
            VehicleType.Create("SUV", "SUV", 7, 5, TransmissionType.Automatic, 69.99m),
            VehicleType.Create("Minivan", "Van", 7, 5, TransmissionType.Automatic, 64.99m),
            VehicleType.Create("Convertible", "Specialty", 4, 2, TransmissionType.Automatic, 89.99m)
        ];
        await _context.VehicleTypes.InsertManyAsync(vehicleTypes, cancellationToken: cancellationToken);
        _logger.LogInformation("Seeded {Count} vehicle types", vehicleTypes.Count);
    }
}
