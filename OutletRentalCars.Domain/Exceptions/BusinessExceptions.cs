namespace OutletRentalCars.Domain.Exceptions;

public class VehicleNotAvailableException : DomainException
{
    public Guid VehicleId { get; }

    public VehicleNotAvailableException(Guid vehicleId, string reason)
        : base($"Vehicle {vehicleId} is not available: {reason}")
    {
        VehicleId = vehicleId;
    }
}

public class InvalidReservationException : DomainException
{
    public Guid ReservationId { get; }

    public InvalidReservationException(Guid reservationId, string reason)
        : base($"Reservation {reservationId} is invalid: {reason}")
    {
        ReservationId = reservationId;
    }
}
