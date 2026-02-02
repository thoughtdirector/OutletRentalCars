namespace OutletRentalCars.Domain.Interfaces;
public interface IUnitOfWork : IDisposable
{
    IVehicleRepository Vehicles { get; }
    IReservationRepository Reservations { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}