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
public class VehicleNotEnabledForMarketException : DomainException
{
    public Guid VehicleId { get; }
    public Guid MarketId { get; }
    public VehicleNotEnabledForMarketException(Guid vehicleId, Guid marketId)
        : base($"Vehicle {vehicleId} is not enabled for market {marketId}")
    {
        VehicleId = vehicleId;
        MarketId = marketId;
    }
}
public class InvalidLocationException : DomainException
{
    public Guid LocationId { get; }
    public InvalidLocationException(Guid locationId, string reason)
        : base($"Location {locationId} is invalid: {reason}")
    {
        LocationId = locationId;
    }
}