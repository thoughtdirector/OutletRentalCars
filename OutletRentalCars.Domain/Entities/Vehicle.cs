using OutletRentalCars.Domain.Enums;
using OutletRentalCars.Domain.Events;
using OutletRentalCars.Domain.Exceptions;
using OutletRentalCars.Domain.ValueObjects;
namespace OutletRentalCars.Domain.Entities;
public class Vehicle
{
    private readonly List<object> _domainEvents = new();
    public Guid Id { get; private set; }
    public string LicensePlate { get; private set; } = string.Empty;
    public Guid VehicleTypeId { get; private set; }
    public Guid CurrentLocationId { get; private set; }
    public VehicleStatus Status { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }
    private readonly List<Guid> _enabledMarketIds = new();
    public IReadOnlyCollection<Guid> EnabledMarketIds => _enabledMarketIds.AsReadOnly();
    public IReadOnlyCollection<object> DomainEvents => _domainEvents.AsReadOnly();
    private Vehicle() { }
    private Vehicle(
        string licensePlate,
        Guid vehicleTypeId,
        Guid currentLocationId,
        List<Guid> enabledMarketIds)
    {
        Id = Guid.NewGuid();
        LicensePlate = licensePlate;
        VehicleTypeId = vehicleTypeId;
        CurrentLocationId = currentLocationId;
        Status = VehicleStatus.Available;
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
        _enabledMarketIds = enabledMarketIds ?? new List<Guid>();
    }
    public static Vehicle Create(
        string licensePlate,
        Guid vehicleTypeId,
        Guid currentLocationId,
        List<Guid> enabledMarketIds)
    {
        if (string.IsNullOrWhiteSpace(licensePlate))
            throw new ArgumentException("License plate cannot be empty", nameof(licensePlate));
        if (vehicleTypeId == Guid.Empty)
            throw new ArgumentException("Vehicle type ID cannot be empty", nameof(vehicleTypeId));
        if (currentLocationId == Guid.Empty)
            throw new ArgumentException("Current location ID cannot be empty", nameof(currentLocationId));
        if (enabledMarketIds == null || !enabledMarketIds.Any())
            throw new ArgumentException("Vehicle must be enabled for at least one market", nameof(enabledMarketIds));
        return new Vehicle(licensePlate, vehicleTypeId, currentLocationId, enabledMarketIds);
    }
    public bool IsAvailableForDateRange(DateRange dateRange, List<Reservation> existingReservations)
    {
        if (Status != VehicleStatus.Available)
            return false;
        var hasConflict = existingReservations.Any(r =>
            r.VehicleId == Id &&
            r.Status != ReservationStatus.Cancelled &&
            r.DateRange.OverlapsWith(dateRange));
        return !hasConflict;
    }
    public bool IsEnabledForMarket(Guid marketId)
    {
        return _enabledMarketIds.Contains(marketId);
    }
    public void Reserve(Guid reservationId, DateRange dateRange)
    {
        if (Status != VehicleStatus.Available)
            throw new VehicleNotAvailableException(Id, $"Current status is {Status}");
        ChangeStatus(VehicleStatus.Reserved);
        _domainEvents.Add(new VehicleReservedEvent(reservationId, Id, dateRange));
    }
    public void Release()
    {
        if (Status == VehicleStatus.Reserved)
        {
            ChangeStatus(VehicleStatus.Available);
        }
    }
    public void ChangeStatus(VehicleStatus newStatus)
    {
        if (Status == newStatus)
            return;
        Status = newStatus;
        UpdatedAt = DateTime.UtcNow;
    }
    public void ClearDomainEvents()
    {
        _domainEvents.Clear();
    }
}