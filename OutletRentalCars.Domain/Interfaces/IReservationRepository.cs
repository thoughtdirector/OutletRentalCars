using OutletRentalCars.Domain.Entities;
using OutletRentalCars.Domain.ValueObjects;
namespace OutletRentalCars.Domain.Interfaces;
public interface IReservationRepository
{
    Task<Reservation?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IEnumerable<Reservation>> GetActiveReservationsByVehicleIdAsync(
        Guid vehicleId,
        CancellationToken cancellationToken = default);
    Task<IEnumerable<Reservation>> GetConflictingReservationsAsync(
        List<Guid> vehicleIds,
        DateRange dateRange,
        CancellationToken cancellationToken = default);
    Task AddAsync(Reservation reservation, CancellationToken cancellationToken = default);
    Task UpdateAsync(Reservation reservation, CancellationToken cancellationToken = default);
    Task DeleteAsync(Reservation reservation, CancellationToken cancellationToken = default);
}