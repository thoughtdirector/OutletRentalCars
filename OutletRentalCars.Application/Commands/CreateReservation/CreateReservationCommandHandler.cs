using OutletRentalCars.Application.DTOs;
using OutletRentalCars.Domain.Entities;
using OutletRentalCars.Domain.Interfaces;
using OutletRentalCars.Domain.ValueObjects;
using OutletRentalCars.Framework.CQRS;
namespace OutletRentalCars.Application.Commands.CreateReservation;
public class CreateReservationCommandHandler : ICommandHandler<CreateReservationCommand, ReservationDto>
{
    private readonly IVehicleRepository _vehicleRepository;
    private readonly IReservationRepository _reservationRepository;
    private readonly ILocationRepository _locationRepository;
    private readonly IVehicleTypeRepository _vehicleTypeRepository;
    private readonly IUnitOfWork _unitOfWork;
    public CreateReservationCommandHandler(
        IVehicleRepository vehicleRepository,
        IReservationRepository reservationRepository,
        ILocationRepository locationRepository,
        IVehicleTypeRepository vehicleTypeRepository,
        IUnitOfWork unitOfWork)
    {
        _vehicleRepository = vehicleRepository;
        _reservationRepository = reservationRepository;
        _locationRepository = locationRepository;
        _vehicleTypeRepository = vehicleTypeRepository;
        _unitOfWork = unitOfWork;
    }
    public async Task<ReservationDto> Handle(
        CreateReservationCommand command,
        CancellationToken cancellationToken)
    {
        var vehicle = await _vehicleRepository.GetByIdAsync(command.VehicleId, cancellationToken);
        if (vehicle == null)
            throw new KeyNotFoundException($"Vehicle {command.VehicleId} not found");
        var pickupLocation = await _locationRepository.GetByIdAsync(command.PickupLocationId, cancellationToken);
        if (pickupLocation == null)
            throw new KeyNotFoundException($"Pickup location {command.PickupLocationId} not found");
        var returnLocation = await _locationRepository.GetByIdAsync(command.ReturnLocationId, cancellationToken);
        if (returnLocation == null)
            throw new KeyNotFoundException($"Return location {command.ReturnLocationId} not found");
        if (!vehicle.IsEnabledForMarket(pickupLocation.MarketId))
            throw new InvalidOperationException($"Vehicle is not enabled for market {pickupLocation.MarketId}");
        var dateRange = new DateRange(command.PickupDate, command.ReturnDate);
        var existingReservations = await _reservationRepository.GetActiveReservationsByVehicleIdAsync(
            command.VehicleId,
            cancellationToken);
        if (!vehicle.IsAvailableForDateRange(dateRange, existingReservations.ToList()))
            throw new InvalidOperationException("Vehicle is not available for the requested dates");
        var vehicleType = await _vehicleTypeRepository.GetByIdAsync(vehicle.VehicleTypeId, cancellationToken);
        if (vehicleType == null)
            throw new KeyNotFoundException($"Vehicle type {vehicle.VehicleTypeId} not found");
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