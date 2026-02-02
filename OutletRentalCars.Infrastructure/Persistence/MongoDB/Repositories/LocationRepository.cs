using MongoDB.Driver;
using OutletRentalCars.Domain.Entities;
using OutletRentalCars.Domain.Interfaces;
namespace OutletRentalCars.Infrastructure.Persistence.MongoDB.Repositories;
public class LocationRepository : ILocationRepository
{
    private readonly MongoDbContext _context;
    public LocationRepository(MongoDbContext context)
    {
        _context = context;
    }
    public async Task<Location?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Locations
            .Find(l => l.Id == id)
            .FirstOrDefaultAsync(cancellationToken);
    }
    public async Task<IEnumerable<Location>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Locations
            .Find(_ => true)
            .ToListAsync(cancellationToken);
    }
    public async Task<IEnumerable<Location>> GetByMarketIdAsync(
        Guid marketId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Locations
            .Find(l => l.MarketId == marketId && l.IsActive)
            .ToListAsync(cancellationToken);
    }
    public async Task AddAsync(Location location, CancellationToken cancellationToken = default)
    {
        await _context.Locations.InsertOneAsync(location, cancellationToken: cancellationToken);
    }
    public async Task UpdateAsync(Location location, CancellationToken cancellationToken = default)
    {
        await _context.Locations.ReplaceOneAsync(
            l => l.Id == location.Id,
            location,
            cancellationToken: cancellationToken);
    }
    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await _context.Locations.DeleteOneAsync(l => l.Id == id, cancellationToken);
    }
}