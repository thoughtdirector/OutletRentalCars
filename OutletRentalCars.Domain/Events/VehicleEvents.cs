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
