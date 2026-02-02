using Microsoft.EntityFrameworkCore;
using OutletRentalCars.Domain.Entities;
using OutletRentalCars.Domain.Enums;
using OutletRentalCars.Domain.Interfaces;
namespace OutletRentalCars.Infrastructure.Persistence.MySQL.Repositories;
public class VehicleRepository : IVehicleRepository
{
    private readonly ApplicationDbContext _context;
    public VehicleRepository(ApplicationDbContext context)
    {
        _context = context;
    }
    public async Task<Vehicle?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Vehicles
            .FirstOrDefaultAsync(v => v.Id == id, cancellationToken);
    }
    public async Task<IEnumerable<Vehicle>> GetAvailableVehiclesAsync(
        Guid locationId,
        Guid marketId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Vehicles
            .Where(v => v.CurrentLocationId == locationId)
            .Where(v => v.Status == VehicleStatus.Available)
            .Where(v => v.EnabledMarketIds.Contains(marketId))
            .ToListAsync(cancellationToken);
    }
    public async Task<IEnumerable<Vehicle>> GetByStatusAsync(
        VehicleStatus status,
        CancellationToken cancellationToken = default)
    {
        return await _context.Vehicles
            .Where(v => v.Status == status)
            .ToListAsync(cancellationToken);
    }
    public async Task<bool> ExistsByLicensePlateAsync(
        string licensePlate,
        CancellationToken cancellationToken = default)
    {
        return await _context.Vehicles
            .AnyAsync(v => v.LicensePlate == licensePlate, cancellationToken);
    }
    public async Task AddAsync(Vehicle vehicle, CancellationToken cancellationToken = default)
    {
        await _context.Vehicles.AddAsync(vehicle, cancellationToken);
    }
    public Task UpdateAsync(Vehicle vehicle, CancellationToken cancellationToken = default)
    {
        _context.Vehicles.Update(vehicle);
        return Task.CompletedTask;
    }
    public Task DeleteAsync(Vehicle vehicle, CancellationToken cancellationToken = default)
    {
        _context.Vehicles.Remove(vehicle);
        return Task.CompletedTask;
    }
}