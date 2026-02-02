using MongoDB.Driver;
using OutletRentalCars.Domain.Entities;
using OutletRentalCars.Domain.Interfaces;
namespace OutletRentalCars.Infrastructure.Persistence.MongoDB.Repositories;
public class VehicleTypeRepository : IVehicleTypeRepository
{
    private readonly MongoDbContext _context;
    public VehicleTypeRepository(MongoDbContext context)
    {
        _context = context;
    }
    public async Task<VehicleType?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.VehicleTypes
            .Find(vt => vt.Id == id)
            .FirstOrDefaultAsync(cancellationToken);
    }
    public async Task<IEnumerable<VehicleType>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.VehicleTypes
            .Find(_ => true)
            .ToListAsync(cancellationToken);
    }
    public async Task<IEnumerable<VehicleType>> GetByCategoryAsync(
        string category,
        CancellationToken cancellationToken = default)
    {
        return await _context.VehicleTypes
            .Find(vt => vt.Category == category)
            .ToListAsync(cancellationToken);
    }
    public async Task AddAsync(VehicleType vehicleType, CancellationToken cancellationToken = default)
    {
        await _context.VehicleTypes.InsertOneAsync(vehicleType, cancellationToken: cancellationToken);
    }
    public async Task UpdateAsync(VehicleType vehicleType, CancellationToken cancellationToken = default)
    {
        await _context.VehicleTypes.ReplaceOneAsync(
            vt => vt.Id == vehicleType.Id,
            vehicleType,
            cancellationToken: cancellationToken);
    }
    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await _context.VehicleTypes.DeleteOneAsync(vt => vt.Id == id, cancellationToken);
    }
}