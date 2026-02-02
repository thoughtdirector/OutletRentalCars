using MediatR;
using OutletRentalCars.Domain.Interfaces;
namespace OutletRentalCars.Infrastructure.Persistence.MySQL.Repositories;
public class UnitOfWork(
    ApplicationDbContext context,
    IPublisher publisher,
    IVehicleRepository vehicleRepository,
    IReservationRepository reservationRepository) : IUnitOfWork
{
    private readonly ApplicationDbContext _context = context;
    private readonly IPublisher _publisher = publisher;
    public IVehicleRepository Vehicles { get; } = vehicleRepository;
    public IReservationRepository Reservations { get; } = reservationRepository;
    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        List<Domain.Entities.Vehicle> domainEntities = _context.ChangeTracker
            .Entries<Domain.Entities.Vehicle>()
            .Select(e => e.Entity)
            .Where(e => e.DomainEvents.Any())
            .ToList();
        List<Domain.Entities.Reservation> reservationEntities = _context.ChangeTracker
            .Entries<Domain.Entities.Reservation>()
            .Select(e => e.Entity)
            .Where(e => e.DomainEvents.Any())
            .ToList();
        List<object> domainEvents = domainEntities
            .SelectMany(e => e.DomainEvents)
            .Concat(reservationEntities.SelectMany(e => e.DomainEvents))
            .ToList();
        domainEntities.ForEach(e => e.ClearDomainEvents());
        reservationEntities.ForEach(e => e.ClearDomainEvents());
        int result = await _context.SaveChangesAsync(cancellationToken);
        foreach (object domainEvent in domainEvents)
        {
            await _publisher.Publish(domainEvent, cancellationToken);
        }
        return result;
    }
    public void Dispose()
    {
        _context.Dispose();
    }
}