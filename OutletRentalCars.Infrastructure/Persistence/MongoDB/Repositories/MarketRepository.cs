using MongoDB.Driver;
using OutletRentalCars.Domain.Entities;
using OutletRentalCars.Domain.Interfaces;
namespace OutletRentalCars.Infrastructure.Persistence.MongoDB.Repositories;
public class MarketRepository : IMarketRepository
{
    private readonly MongoDbContext _context;
    public MarketRepository(MongoDbContext context)
    {
        _context = context;
    }
    public async Task<Market?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Markets
            .Find(m => m.Id == id)
            .FirstOrDefaultAsync(cancellationToken);
    }
    public async Task<IEnumerable<Market>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Markets
            .Find(_ => true)
            .ToListAsync(cancellationToken);
    }
    public async Task<IEnumerable<Market>> GetActiveMarketsAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Markets
            .Find(m => m.IsActive)
            .ToListAsync(cancellationToken);
    }
    public async Task AddAsync(Market market, CancellationToken cancellationToken = default)
    {
        await _context.Markets.InsertOneAsync(market, cancellationToken: cancellationToken);
    }
    public async Task UpdateAsync(Market market, CancellationToken cancellationToken = default)
    {
        await _context.Markets.ReplaceOneAsync(
            m => m.Id == market.Id,
            market,
            cancellationToken: cancellationToken);
    }
    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await _context.Markets.DeleteOneAsync(m => m.Id == id, cancellationToken);
    }
}