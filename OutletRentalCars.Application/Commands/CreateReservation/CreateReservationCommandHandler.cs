using OutletRentalCars.Application.DTOs;
using OutletRentalCars.Domain.Entities;
using OutletRentalCars.Domain.Interfaces;
using OutletRentalCars.Domain.ValueObjects;
using OutletRentalCars.Framework.CQRS;
using Microsoft.Extensions.Logging;
namespace OutletRentalCars.Application.Commands.CreateReservation;
public class CreateReservationCommandHandler(
    IVehicleRepository vehicleRepository,
    IReservationRepository reservationRepository,
    ILocationRepository locationRepository,
    IVehicleTypeRepository vehicleTypeRepository,
    IUnitOfWork unitOfWork,
    ILogger<CreateReservationCommandHandler> logger) : ICommandHandler<CreateReservationCommand, ReservationDto>
{
    private readonly IVehicleRepository _vehicleRepository = vehicleRepository;
    private readonly IReservationRepository _reservationRepository = reservationRepository;
    private readonly ILocationRepository _locationRepository = locationRepository;
    private readonly IVehicleTypeRepository _vehicleTypeRepository = vehicleTypeRepository;
    private readonly IUnitOfWork _unitOfWork = unitOfWork;
    private readonly ILogger<CreateReservationCommandHandler> _logger = logger;
    public async Task<ReservationDto> Handle(
        CreateReservationCommand command,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation(
            "Processing reservation creation for vehicle {VehicleId}",
            command.VehicleId);

        var vehicle = await _vehicleRepository.GetByIdAsync(command.VehicleId, cancellationToken);
        if (vehicle is null)
        {
            _logger.LogWarning("Vehicle {VehicleId} not found", command.VehicleId);
            throw new KeyNotFoundException($"Vehicle {command.VehicleId} not found");
        }

        var pickupLocation = await _locationRepository.GetByIdAsync(command.PickupLocationId, cancellationToken);
        if (pickupLocation is null)
        {
            _logger.LogWarning("Pickup location {LocationId} not found", command.PickupLocationId);
            throw new KeyNotFoundException($"Pickup location {command.PickupLocationId} not found");
        }

        var returnLocation = await _locationRepository.GetByIdAsync(command.ReturnLocationId, cancellationToken);
        if (returnLocation is null)
        {
            _logger.LogWarning("Return location {LocationId} not found", command.ReturnLocationId);
            throw new KeyNotFoundException($"Return location {command.ReturnLocationId} not found");
        }

        if (!vehicle.IsEnabledForMarket(pickupLocation.MarketId))
        {
            _logger.LogWarning(
                "Vehicle {VehicleId} is not enabled for market {MarketId}",
                command.VehicleId,
                pickupLocation.MarketId);
            throw new InvalidOperationException($"Vehicle is not enabled for market {pickupLocation.MarketId}");
        }

        var dateRange = new DateRange(command.PickupDate, command.ReturnDate);
        var existingReservations = await _reservationRepository.GetActiveReservationsByVehicleIdAsync(
            command.VehicleId,
            cancellationToken);
        
        var existingReservationsList = existingReservations.ToList();
        if (!vehicle.IsAvailableForDateRange(dateRange, existingReservationsList))
        {
            _logger.LogWarning(
                "Vehicle {VehicleId} is not available for the requested date range",
                command.VehicleId);
            throw new InvalidOperationException("Vehicle is not available for the requested dates");
        }

        var vehicleType = await _vehicleTypeRepository.GetByIdAsync(vehicle.VehicleTypeId, cancellationToken);
        if (vehicleType is null)
        {
            _logger.LogWarning("Vehicle type {VehicleTypeId} not found", vehicle.VehicleTypeId);
            throw new KeyNotFoundException($"Vehicle type {vehicle.VehicleTypeId} not found");
        }
        var totalPrice = vehicleType.BasePricePerDay * dateRange.DurationInDays;
        var reservation = Reservation.Create(
            command.VehicleId,
            command.PickupLocationId,
            command.ReturnLocationId,
            dateRange,
            command.CustomerName,
            command.CustomerEmail,
            totalPrice);
        await _reservationRepository.AddAsync(reservation, cancellationToken);
        vehicle.Reserve(reservation.Id, dateRange);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        var result = new ReservationDto
        {
            Id = reservation.Id,
            VehicleId = reservation.VehicleId,
            VehicleLicensePlate = vehicle.LicensePlate,
            PickupLocationId = reservation.PickupLocationId,
            PickupLocationName = pickupLocation.Name,
            ReturnLocationId = reservation.ReturnLocationId,
            ReturnLocationName = returnLocation.Name,
            PickupDate = reservation.DateRange.StartDate,
            ReturnDate = reservation.DateRange.EndDate,
            Status = reservation.Status.ToString(),
            CustomerName = reservation.CustomerName,
            CustomerEmail = reservation.CustomerEmail,
            TotalPrice = reservation.TotalPrice,
            CreatedAt = reservation.CreatedAt
        };
        return result;
    }
}