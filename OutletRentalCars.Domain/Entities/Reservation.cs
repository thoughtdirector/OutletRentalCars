using OutletRentalCars.Domain.Enums;
using OutletRentalCars.Domain.Events;
using OutletRentalCars.Domain.Exceptions;
using OutletRentalCars.Domain.ValueObjects;
namespace OutletRentalCars.Domain.Entities;
public class Reservation
{
    private readonly List<object> _domainEvents = new();
    public Guid Id { get; private set; }
    public Guid VehicleId { get; private set; }
    public Guid PickupLocationId { get; private set; }
    public Guid ReturnLocationId { get; private set; }
    public DateRange DateRange { get; private set; } = null!;
    public ReservationStatus Status { get; private set; }
    public string CustomerName { get; private set; } = string.Empty;
    public string CustomerEmail { get; private set; } = string.Empty;
    public decimal TotalPrice { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }
    public IReadOnlyCollection<object> DomainEvents => _domainEvents.AsReadOnly();
    private Reservation() { }
    private Reservation(
        Guid vehicleId,
        Guid pickupLocationId,
        Guid returnLocationId,
        DateRange dateRange,
        string customerName,
        string customerEmail,
        decimal totalPrice)
    {
        Id = Guid.NewGuid();
        VehicleId = vehicleId;
        PickupLocationId = pickupLocationId;
        ReturnLocationId = returnLocationId;
        DateRange = dateRange;
        Status = ReservationStatus.Pending;
        CustomerName = customerName;
        CustomerEmail = customerEmail;
        TotalPrice = totalPrice;
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }
    public static Reservation Create(
        Guid vehicleId,
        Guid pickupLocationId,
        Guid returnLocationId,
        DateRange dateRange,
        string customerName,
        string customerEmail,
        decimal totalPrice)
    {
        if (vehicleId == Guid.Empty)
            throw new ArgumentException("Vehicle ID cannot be empty", nameof(vehicleId));
        if (pickupLocationId == Guid.Empty)
            throw new ArgumentException("Pickup location ID cannot be empty", nameof(pickupLocationId));
        if (returnLocationId == Guid.Empty)
            throw new ArgumentException("Return location ID cannot be empty", nameof(returnLocationId));
        if (dateRange == null)
            throw new ArgumentNullException(nameof(dateRange));
        if (string.IsNullOrWhiteSpace(customerName))
            throw new ArgumentException("Customer name cannot be empty", nameof(customerName));
        if (string.IsNullOrWhiteSpace(customerEmail))
            throw new ArgumentException("Customer email cannot be empty", nameof(customerEmail));
        if (totalPrice <= 0)
            throw new ArgumentException("Total price must be positive", nameof(totalPrice));
        var reservation = new Reservation(
            vehicleId,
            pickupLocationId,
            returnLocationId,
            dateRange,
            customerName,
            customerEmail,
            totalPrice);
        reservation._domainEvents.Add(new ReservationCreatedEvent(reservation.Id, vehicleId, dateRange));
        return reservation;
    }
    public void Confirm()
    {
        if (Status != ReservationStatus.Pending)
            throw new InvalidReservationException(Id, $"Cannot confirm reservation with status {Status}");
        Status = ReservationStatus.Confirmed;
        UpdatedAt = DateTime.UtcNow;
        _domainEvents.Add(new ReservationConfirmedEvent(Id, VehicleId));
    }
    public void Cancel(string reason)
    {
        if (Status == ReservationStatus.Cancelled)
            return;
        if (Status == ReservationStatus.Completed)
            throw new InvalidReservationException(Id, "Cannot cancel a completed reservation");
        if (Status == ReservationStatus.InProgress)
            throw new InvalidReservationException(Id, "Cannot cancel an in-progress reservation");
        Status = ReservationStatus.Cancelled;
        UpdatedAt = DateTime.UtcNow;
        _domainEvents.Add(new ReservationCancelledEvent(Id, VehicleId, reason));
    }
    public void ClearDomainEvents()
    {
        _domainEvents.Clear();
    }
    public bool ConflictsWith(DateRange other)
    {
        if (Status == ReservationStatus.Cancelled)
            return false;
        return DateRange.OverlapsWith(other);
    }
}