using OutletRentalCars.Domain.ValueObjects;
namespace OutletRentalCars.Domain.Entities;
public class Location
{
    public Guid Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string Address { get; private set; } = string.Empty;
    public Guid MarketId { get; private set; }
    public Coordinates Coordinates { get; private set; } = null!;
    public bool IsActive { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }
    private Location() { }
    private Location(Guid id, string name, string address, Guid marketId, Coordinates coordinates)
    {
        Id = id;
        Name = name;
        Address = address;
        MarketId = marketId;
        Coordinates = coordinates;
        IsActive = true;
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }
    public static Location Create(string name, string address, Guid marketId, Coordinates coordinates)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Location name cannot be empty", nameof(name));
        if (string.IsNullOrWhiteSpace(address))
            throw new ArgumentException("Address cannot be empty", nameof(address));
        if (marketId == Guid.Empty)
            throw new ArgumentException("Market ID cannot be empty", nameof(marketId));
        if (coordinates == null)
            throw new ArgumentNullException(nameof(coordinates));
        return new Location(Guid.NewGuid(), name, address, marketId, coordinates);
    }
    public void UpdateCoordinates(Coordinates newCoordinates)
    {
        Coordinates = newCoordinates ?? throw new ArgumentNullException(nameof(newCoordinates));
        UpdatedAt = DateTime.UtcNow;
    }
    public void Activate()
    {
        IsActive = true;
        UpdatedAt = DateTime.UtcNow;
    }
    public void Deactivate()
    {
        IsActive = false;
        UpdatedAt = DateTime.UtcNow;
    }
}