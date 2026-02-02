using OutletRentalCars.Domain.Entities;
namespace OutletRentalCars.Domain.Interfaces;
public interface IMarketRepository
{
    Task<Market?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IEnumerable<Market>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<IEnumerable<Market>> GetActiveMarketsAsync(CancellationToken cancellationToken = default);
    Task AddAsync(Market market, CancellationToken cancellationToken = default);
    Task UpdateAsync(Market market, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
public interface ILocationRepository
{
    Task<Location?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IEnumerable<Location>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<IEnumerable<Location>> GetByMarketIdAsync(Guid marketId, CancellationToken cancellationToken = default);
    Task AddAsync(Location location, CancellationToken cancellationToken = default);
    Task UpdateAsync(Location location, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
public interface IVehicleTypeRepository
{
    Task<VehicleType?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IEnumerable<VehicleType>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<IEnumerable<VehicleType>> GetByCategoryAsync(string category, CancellationToken cancellationToken = default);
    Task AddAsync(VehicleType vehicleType, CancellationToken cancellationToken = default);
    Task UpdateAsync(VehicleType vehicleType, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}