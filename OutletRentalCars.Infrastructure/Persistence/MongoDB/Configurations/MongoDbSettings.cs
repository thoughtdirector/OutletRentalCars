namespace OutletRentalCars.Infrastructure.Persistence.MongoDB.Configurations;
public class MongoDbSettings
{
    public string ConnectionString { get; set; } = string.Empty;
    public string DatabaseName { get; set; } = string.Empty;
    public string MarketsCollection { get; set; } = "Markets";
    public string LocationsCollection { get; set; } = "Locations";
    public string VehicleTypesCollection { get; set; } = "VehicleTypes";
}