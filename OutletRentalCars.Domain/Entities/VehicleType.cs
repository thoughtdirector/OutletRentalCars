using OutletRentalCars.Domain.Enums;
namespace OutletRentalCars.Domain.Entities;
public class VehicleType
{
    public Guid Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string Category { get; private set; } = string.Empty;
    public int PassengerCapacity { get; private set; }
    public int DoorsCount { get; private set; }
    public TransmissionType Transmission { get; private set; }
    public decimal BasePricePerDay { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }
    private VehicleType() { }
    private VehicleType(
        Guid id,
        string name,
        string category,
        int passengerCapacity,
        int doorsCount,
        TransmissionType transmission,
        decimal basePricePerDay)
    {
        Id = id;
        Name = name;
        Category = category;
        PassengerCapacity = passengerCapacity;
        DoorsCount = doorsCount;
        Transmission = transmission;
        BasePricePerDay = basePricePerDay;
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }
    public static VehicleType Create(
        string name,
        string category,
        int passengerCapacity,
        int doorsCount,
        TransmissionType transmission,
        decimal basePricePerDay)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Vehicle type name cannot be empty", nameof(name));
        if (string.IsNullOrWhiteSpace(category))
            throw new ArgumentException("Category cannot be empty", nameof(category));
        if (passengerCapacity <= 0)
            throw new ArgumentException("Passenger capacity must be positive", nameof(passengerCapacity));
        if (doorsCount <= 0)
            throw new ArgumentException("Doors count must be positive", nameof(doorsCount));
        if (basePricePerDay <= 0)
            throw new ArgumentException("Base price must be positive", nameof(basePricePerDay));
        return new VehicleType(
            Guid.NewGuid(),
            name,
            category,
            passengerCapacity,
            doorsCount,
            transmission,
            basePricePerDay);
    }
    public void UpdatePrice(decimal newPrice)
    {
        if (newPrice <= 0)
            throw new ArgumentException("Price must be positive", nameof(newPrice));
        BasePricePerDay = newPrice;
        UpdatedAt = DateTime.UtcNow;
    }
}