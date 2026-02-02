using MediatR;
using OutletRentalCars.Domain.ValueObjects;
namespace OutletRentalCars.Domain.Events;
public record ReservationCreatedEvent(
    Guid EventId,
    DateTime OccurredOn,
    Guid ReservationId,
    Guid VehicleId,
    DateRange DateRange) : INotification
{
    public ReservationCreatedEvent(Guid reservationId, Guid vehicleId, DateRange dateRange)
        : this(Guid.NewGuid(), DateTime.UtcNow, reservationId, vehicleId, dateRange)
    {
    }
}
public record ReservationConfirmedEvent(
    Guid EventId,
    DateTime OccurredOn,
    Guid ReservationId,
    Guid VehicleId) : INotification
{
    public ReservationConfirmedEvent(Guid reservationId, Guid vehicleId)
        : this(Guid.NewGuid(), DateTime.UtcNow, reservationId, vehicleId)
    {
    }
}
public record ReservationCancelledEvent(
    Guid EventId,
    DateTime OccurredOn,
    Guid ReservationId,
    Guid VehicleId,
    string Reason) : INotification
{
    public ReservationCancelledEvent(Guid reservationId, Guid vehicleId, string reason)
        : this(Guid.NewGuid(), DateTime.UtcNow, reservationId, vehicleId, reason)
    {
    }
}
public record ReservationCompletedEvent(
    Guid EventId,
    DateTime OccurredOn,
    Guid ReservationId,
    Guid VehicleId) : INotification
{
    public ReservationCompletedEvent(Guid reservationId, Guid vehicleId)
        : this(Guid.NewGuid(), DateTime.UtcNow, reservationId, vehicleId)
    {
    }
}