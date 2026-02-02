using OutletRentalCars.Application.DTOs;
using OutletRentalCars.Domain.Entities;
using OutletRentalCars.Domain.Interfaces;
using OutletRentalCars.Framework.CQRS;
using Microsoft.Extensions.Logging;
namespace OutletRentalCars.Application.Queries.GetReservation;
public class GetReservationQueryHandler(
    IReservationRepository reservationRepository,
    IVehicleRepository vehicleRepository,
    ILocationRepository locationRepository,
    ILogger<GetReservationQueryHandler> logger) : IQueryHandler<GetReservationQuery, ReservationDto>
{
    private readonly IReservationRepository _reservationRepository = reservationRepository;
    private readonly IVehicleRepository _vehicleRepository = vehicleRepository;
    private readonly ILocationRepository _locationRepository = locationRepository;
    private readonly ILogger<GetReservationQueryHandler> _logger = logger;
    public async Task<ReservationDto> Handle(
        GetReservationQuery query,
        CancellationToken cancellationToken)
    {
        Reservation? reservation = await _reservationRepository.GetByIdAsync(
            query.ReservationId,
            cancellationToken);
        
        if (reservation is null)
        {
            _logger.LogWarning("Reservation {ReservationId} not found", query.ReservationId);
            throw new KeyNotFoundException($"Reservation {query.ReservationId} not found");
        }
        
        Vehicle? vehicle = await _vehicleRepository.GetByIdAsync(
            reservation.VehicleId,
            cancellationToken);
        Location? pickupLocation = await _locationRepository.GetByIdAsync(
            reservation.PickupLocationId,
            cancellationToken);
        Location? returnLocation = await _locationRepository.GetByIdAsync(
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