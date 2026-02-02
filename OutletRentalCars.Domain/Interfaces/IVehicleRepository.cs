using OutletRentalCars.Domain.Entities;
using OutletRentalCars.Domain.Enums;
namespace OutletRentalCars.Domain.Interfaces;
public interface IVehicleRepository
{
    Task<Vehicle?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IEnumerable<Vehicle>> GetAvailableVehiclesAsync(
        Guid locationId,
        Guid marketId,
        CancellationToken cancellationToken = default);
    Task<IEnumerable<Vehicle>> GetByStatusAsync(
        VehicleStatus status,
        CancellationToken cancellationToken = default);
    Task<bool> ExistsByLicensePlateAsync(
        string licensePlate,
        CancellationToken cancellationToken = default);
    Task AddAsync(Vehicle vehicle, CancellationToken cancellationToken = default);
    Task UpdateAsync(Vehicle vehicle, CancellationToken cancellationToken = default);
    Task DeleteAsync(Vehicle vehicle, CancellationToken cancellationToken = default);
}