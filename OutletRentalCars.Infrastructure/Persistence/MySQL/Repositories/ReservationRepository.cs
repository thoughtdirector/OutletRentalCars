using Microsoft.EntityFrameworkCore;
using OutletRentalCars.Domain.Entities;
using OutletRentalCars.Domain.Enums;
using OutletRentalCars.Domain.Interfaces;
using OutletRentalCars.Domain.ValueObjects;
namespace OutletRentalCars.Infrastructure.Persistence.MySQL.Repositories;
public class ReservationRepository : IReservationRepository
{
    private readonly ApplicationDbContext _context;
    public ReservationRepository(ApplicationDbContext context)
    {
        _context = context;
    }
    public async Task<Reservation?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Reservations
            .FirstOrDefaultAsync(r => r.Id == id, cancellationToken);
    }
    public async Task<IEnumerable<Reservation>> GetActiveReservationsByVehicleIdAsync(
        Guid vehicleId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Reservations
            .Where(r => r.VehicleId == vehicleId)
            .Where(r => r.Status != ReservationStatus.Cancelled && r.Status != ReservationStatus.Completed)
            .ToListAsync(cancellationToken);
    }
    public async Task<IEnumerable<Reservation>> GetConflictingReservationsAsync(
        List<Guid> vehicleIds,
        DateRange dateRange,
        CancellationToken cancellationToken = default)
    {
        return await _context.Reservations
            .Where(r => vehicleIds.Contains(r.VehicleId))
            .Where(r => r.Status != ReservationStatus.Cancelled)
            .Where(r => r.DateRange.StartDate < dateRange.EndDate && dateRange.StartDate < r.DateRange.EndDate)
            .ToListAsync(cancellationToken);
    }
    public async Task AddAsync(Reservation reservation, CancellationToken cancellationToken = default)
    {
        await _context.Reservations.AddAsync(reservation, cancellationToken);
    }
    public Task UpdateAsync(Reservation reservation, CancellationToken cancellationToken = default)
    {
        _context.Reservations.Update(reservation);
        return Task.CompletedTask;
    }
    public Task DeleteAsync(Reservation reservation, CancellationToken cancellationToken = default)
    {
        _context.Reservations.Remove(reservation);
        return Task.CompletedTask;
    }
}