using OutletRentalCars.Application.DTOs;
using OutletRentalCars.Domain.Interfaces;
using OutletRentalCars.Framework.CQRS;
namespace OutletRentalCars.Application.Queries.GetReservation;
public class GetReservationQueryHandler : IQueryHandler<GetReservationQuery, ReservationDto>
{
    private readonly IReservationRepository _reservationRepository;
    private readonly IVehicleRepository _vehicleRepository;
    private readonly ILocationRepository _locationRepository;
    public GetReservationQueryHandler(
        IReservationRepository reservationRepository,
        IVehicleRepository vehicleRepository,
        ILocationRepository locationRepository)
    {
        _reservationRepository = reservationRepository;
        _vehicleRepository = vehicleRepository;
        _locationRepository = locationRepository;
    }
    public async Task<ReservationDto> Handle(
        GetReservationQuery query,
        CancellationToken cancellationToken)
    {
        var reservation = await _reservationRepository.GetByIdAsync(
            query.ReservationId,
            cancellationToken);
        if (reservation == null)
            throw new KeyNotFoundException($"Reservation {query.ReservationId} not found");
        var vehicle = await _vehicleRepository.GetByIdAsync(
            reservation.VehicleId,
            cancellationToken);
        var pickupLocation = await _locationRepository.GetByIdAsync(
            reservation.PickupLocationId,
            cancellationToken);
        var returnLocation = await _locationRepository.GetByIdAsync(
            reservation.ReturnLocationId,
            cancellationToken);
        return new ReservationDto
        {
            Id = reservation.Id,
            VehicleId = reservation.VehicleId,
            VehicleLicensePlate = vehicle?.LicensePlate ?? "N/A",
            PickupLocationId = reservation.PickupLocationId,
            PickupLocationName = pickupLocation?.Name ?? "N/A",
            ReturnLocationId = reservation.ReturnLocationId,
            ReturnLocationName = returnLocation?.Name ?? "N/A",
            PickupDate = reservation.DateRange.StartDate,
            ReturnDate = reservation.DateRange.EndDate,
            Status = reservation.Status.ToString(),
            CustomerName = reservation.CustomerName,
            CustomerEmail = reservation.CustomerEmail,
            TotalPrice = reservation.TotalPrice,
            CreatedAt = reservation.CreatedAt
        };
    }
}