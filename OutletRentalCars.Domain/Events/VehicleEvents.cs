using MediatR;
using OutletRentalCars.Domain.ValueObjects;
namespace OutletRentalCars.Domain.Events;
public record VehicleReservedEvent(
    Guid EventId,
    DateTime OccurredOn,
    Guid ReservationId,
    Guid VehicleId,
    DateRange DateRange) : INotification
{
    public VehicleReservedEvent(Guid reservationId, Guid vehicleId, DateRange dateRange)
        : this(Guid.NewGuid(), DateTime.UtcNow, reservationId, vehicleId, dateRange)
    {
    }
}
public record VehicleReleasedEvent(
    Guid EventId,
    DateTime OccurredOn,
    Guid VehicleId) : INotification
{
    public VehicleReleasedEvent(Guid vehicleId)
        : this(Guid.NewGuid(), DateTime.UtcNow, vehicleId)
    {
    }
}
public record VehicleStatusChangedEvent(
    Guid EventId,
    DateTime OccurredOn,
    Guid VehicleId,
    string OldStatus,
    string NewStatus) : INotification
{
    public VehicleStatusChangedEvent(Guid vehicleId, string oldStatus, string newStatus)
        : this(Guid.NewGuid(), DateTime.UtcNow, vehicleId, oldStatus, newStatus)
    {
    }
}