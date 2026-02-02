using Microsoft.Extensions.Options;
using MongoDB.Driver;
using OutletRentalCars.Domain.Entities;
using OutletRentalCars.Infrastructure.Persistence.MongoDB.Configurations;
namespace OutletRentalCars.Infrastructure.Persistence.MongoDB;
public class MongoDbContext
{
    private readonly IMongoDatabase _database;
    private readonly MongoDbSettings _settings;
    public MongoDbContext(IOptions<MongoDbSettings> settings)
    {
        _settings = settings.Value;
        var client = new MongoClient(_settings.ConnectionString);
        _database = client.GetDatabase(_settings.DatabaseName);
    }
    public IMongoCollection<Market> Markets =>
        _database.GetCollection<Market>(_settings.MarketsCollection);
    public IMongoCollection<Location> Locations =>
        _database.GetCollection<Location>(_settings.LocationsCollection);
    public IMongoCollection<VehicleType> VehicleTypes =>
        _database.GetCollection<VehicleType>(_settings.VehicleTypesCollection);
}