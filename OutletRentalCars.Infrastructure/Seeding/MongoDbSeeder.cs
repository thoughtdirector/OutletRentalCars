using System.Reflection;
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
            CreateMarketWithId(SeedIds.Markets.US, "US", "United States", "USD"),
            CreateMarketWithId(SeedIds.Markets.Canada, "CA", "Canada", "CAD"),
            CreateMarketWithId(SeedIds.Markets.Mexico, "MX", "Mexico", "MXN")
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

        List<Location> locations =
        [
            CreateLocationWithId(SeedIds.Locations.JfkAirport, "JFK Airport", "Queens, NY 11430", SeedIds.Markets.US, new Coordinates(40.6413m, -73.7781m)),
            CreateLocationWithId(SeedIds.Locations.LaGuardiaAirport, "LaGuardia Airport", "Queens, NY 11371", SeedIds.Markets.US, new Coordinates(40.7769m, -73.8740m)),
            CreateLocationWithId(SeedIds.Locations.ManhattanDowntown, "Manhattan Downtown", "100 Wall St, New York, NY 10005", SeedIds.Markets.US, new Coordinates(40.7074m, -74.0113m)),
            CreateLocationWithId(SeedIds.Locations.LaxAirport, "LAX Airport", "1 World Way, Los Angeles, CA 90045", SeedIds.Markets.US, new Coordinates(33.9425m, -118.4081m)),
            CreateLocationWithId(SeedIds.Locations.Hollywood, "Hollywood", "6801 Hollywood Blvd, Los Angeles, CA 90028", SeedIds.Markets.US, new Coordinates(34.0928m, -118.3287m)),
            CreateLocationWithId(SeedIds.Locations.MiamiAirport, "Miami Airport", "2100 NW 42nd Ave, Miami, FL 33142", SeedIds.Markets.US, new Coordinates(25.7959m, -80.2870m)),
            CreateLocationWithId(SeedIds.Locations.SouthBeach, "South Beach", "1001 Ocean Dr, Miami Beach, FL 33139", SeedIds.Markets.US, new Coordinates(25.7907m, -80.1300m))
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
            CreateVehicleTypeWithId(SeedIds.VehicleTypes.Economy, "Economy", "Economy", 4, 4, TransmissionType.Automatic, 29.99m),
            CreateVehicleTypeWithId(SeedIds.VehicleTypes.Compact, "Compact", "Economy", 5, 4, TransmissionType.Automatic, 34.99m),
            CreateVehicleTypeWithId(SeedIds.VehicleTypes.Intermediate, "Intermediate", "Standard", 5, 4, TransmissionType.Automatic, 39.99m),
            CreateVehicleTypeWithId(SeedIds.VehicleTypes.Standard, "Standard", "Standard", 5, 4, TransmissionType.Automatic, 44.99m),
            CreateVehicleTypeWithId(SeedIds.VehicleTypes.FullSize, "Full Size", "Standard", 5, 4, TransmissionType.Automatic, 49.99m),
            CreateVehicleTypeWithId(SeedIds.VehicleTypes.Premium, "Premium", "Premium", 5, 4, TransmissionType.Automatic, 59.99m),
            CreateVehicleTypeWithId(SeedIds.VehicleTypes.Luxury, "Luxury", "Premium", 5, 4, TransmissionType.Automatic, 79.99m),
            CreateVehicleTypeWithId(SeedIds.VehicleTypes.Suv, "SUV", "SUV", 7, 5, TransmissionType.Automatic, 69.99m),
            CreateVehicleTypeWithId(SeedIds.VehicleTypes.Minivan, "Minivan", "Van", 7, 5, TransmissionType.Automatic, 64.99m),
            CreateVehicleTypeWithId(SeedIds.VehicleTypes.Convertible, "Convertible", "Specialty", 4, 2, TransmissionType.Automatic, 89.99m)
        ];

        await _context.VehicleTypes.InsertManyAsync(vehicleTypes, cancellationToken: cancellationToken);
        _logger.LogInformation("Seeded {Count} vehicle types", vehicleTypes.Count);
    }

    private static Market CreateMarketWithId(Guid id, string countryCode, string countryName, string currency)
    {
        Market market = Market.Create(countryCode, countryName, currency);
        SetEntityId(market, id);
        return market;
    }

    private static Location CreateLocationWithId(Guid id, string name, string address, Guid marketId, Coordinates coordinates)
    {
        Location location = Location.Create(name, address, marketId, coordinates);
        SetEntityId(location, id);
        return location;
    }

    private static VehicleType CreateVehicleTypeWithId(Guid id, string name, string category, int passengerCapacity, int doorsCount, TransmissionType transmission, decimal basePricePerDay)
    {
        VehicleType vehicleType = VehicleType.Create(name, category, passengerCapacity, doorsCount, transmission, basePricePerDay);
        SetEntityId(vehicleType, id);
        return vehicleType;
    }

    private static void SetEntityId<T>(T entity, Guid id) where T : class
    {
        PropertyInfo? idProperty = typeof(T).GetProperty("Id", BindingFlags.Public | BindingFlags.Instance);
        idProperty?.SetValue(entity, id);
    }
}
