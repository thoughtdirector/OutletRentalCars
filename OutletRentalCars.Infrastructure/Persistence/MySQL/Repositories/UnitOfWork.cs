using MediatR;
using OutletRentalCars.Domain.Interfaces;
namespace OutletRentalCars.Infrastructure.Persistence.MySQL.Repositories;
public class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _context;
    private readonly IPublisher _publisher;
    public IVehicleRepository Vehicles { get; }
    public IReservationRepository Reservations { get; }
    public UnitOfWork(
        ApplicationDbContext context,
        IPublisher publisher,
        IVehicleRepository vehicleRepository,
        IReservationRepository reservationRepository)
    {
        _context = context;
        _publisher = publisher;
        Vehicles = vehicleRepository;
        Reservations = reservationRepository;
    }
    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var domainEntities = _context.ChangeTracker
            .Entries<Domain.Entities.Vehicle>()
            .Select(e => e.Entity)
            .Where(e => e.DomainEvents.Any())
            .ToList();
        var reservationEntities = _context.ChangeTracker
            .Entries<Domain.Entities.Reservation>()
            .Select(e => e.Entity)
            .Where(e => e.DomainEvents.Any())
            .ToList();
        var domainEvents = domainEntities
            .SelectMany(e => e.DomainEvents)
            .Concat(reservationEntities.SelectMany(e => e.DomainEvents))
            .ToList();
        domainEntities.ForEach(e => e.ClearDomainEvents());
        reservationEntities.ForEach(e => e.ClearDomainEvents());
        var result = await _context.SaveChangesAsync(cancellationToken);
        foreach (var domainEvent in domainEvents)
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