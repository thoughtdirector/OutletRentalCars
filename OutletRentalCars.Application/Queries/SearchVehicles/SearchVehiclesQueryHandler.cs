using OutletRentalCars.Application.DTOs;
using OutletRentalCars.Domain.Entities;
using OutletRentalCars.Domain.Enums;
using OutletRentalCars.Domain.Interfaces;
using OutletRentalCars.Domain.ValueObjects;
using OutletRentalCars.Framework.CQRS;
using Microsoft.Extensions.Logging;
namespace OutletRentalCars.Application.Queries.SearchVehicles;
public class SearchVehiclesQueryHandler(
    IVehicleRepository vehicleRepository,
    IReservationRepository reservationRepository,
    ILocationRepository locationRepository,
    IVehicleTypeRepository vehicleTypeRepository,
    ILogger<SearchVehiclesQueryHandler> logger) : IQueryHandler<SearchVehiclesQuery, List<VehicleDto>>
{
    private readonly IVehicleRepository _vehicleRepository = vehicleRepository;
    private readonly IReservationRepository _reservationRepository = reservationRepository;
    private readonly ILocationRepository _locationRepository = locationRepository;
    private readonly IVehicleTypeRepository _vehicleTypeRepository = vehicleTypeRepository;
    private readonly ILogger<SearchVehiclesQueryHandler> _logger = logger;
    public async Task<List<VehicleDto>> Handle(
        SearchVehiclesQuery query,
        CancellationToken cancellationToken)
    {
        Location? pickupLocation = await _locationRepository.GetByIdAsync(query.PickupLocationId, cancellationToken);
        if (pickupLocation is null)
        {
            _logger.LogWarning("Pickup location {LocationId} not found", query.PickupLocationId);
            throw new KeyNotFoundException($"Pickup location {query.PickupLocationId} not found");
        }

        DateRange dateRange = new(query.PickupDate, query.ReturnDate);
        IEnumerable<Vehicle> vehicles = await _vehicleRepository.GetAvailableVehiclesAsync(
            query.PickupLocationId,
            pickupLocation.MarketId,
            cancellationToken);

        List<Vehicle> availableVehicles = vehicles
            .Where(v => v.Status == VehicleStatus.Available)
            .ToList();

        if (availableVehicles.Count == 0)
        {
            _logger.LogInformation("No available vehicles found at location {LocationId}", query.PickupLocationId);
            return [];
        }

        List<Guid> vehicleIds = availableVehicles.Select(v => v.Id).ToList();
        IEnumerable<Reservation> activeReservations = await _reservationRepository.GetConflictingReservationsAsync(
            vehicleIds,
            dateRange,
            cancellationToken);

        List<Vehicle> availableWithoutConflicts = availableVehicles
            .Where(v => v.IsAvailableForDateRange(dateRange, activeReservations.ToList()))
            .ToList();

        if (availableWithoutConflicts.Count == 0)
        {
            _logger.LogInformation(
                "No vehicles available without conflicts for date range {StartDate} to {EndDate}",
                dateRange.StartDate,
                dateRange.EndDate);
            return [];
        }

        List<Guid> vehicleTypeIds = availableWithoutConflicts
            .Select(v => v.VehicleTypeId)
            .Distinct()
            .ToList();

        Dictionary<Guid, Domain.Entities.VehicleType> vehicleTypes = new();
        foreach (Guid typeId in vehicleTypeIds)
        {
            Domain.Entities.VehicleType? type = await _vehicleTypeRepository.GetByIdAsync(typeId, cancellationToken);
            if (type is not null)
                vehicleTypes[typeId] = type;
        }
        
        return availableWithoutConflicts.Select(v =>
        {
            Domain.Entities.VehicleType? vehicleType = vehicleTypes.GetValueOrDefault(v.VehicleTypeId);
            return new VehicleDto
            {
                Id = v.Id,
                LicensePlate = v.LicensePlate,
                VehicleTypeId = v.VehicleTypeId,
                VehicleTypeName = vehicleType?.Name ?? "Unknown",
                Category = vehicleType?.Category ?? "Unknown",
                PassengerCapacity = vehicleType?.PassengerCapacity ?? 0,
                Transmission = vehicleType?.Transmission.ToString() ?? "Unknown",
                PricePerDay = vehicleType?.BasePricePerDay ?? 0,
                CurrentLocationId = v.CurrentLocationId,
                LocationName = pickupLocation.Name,
                Status = v.Status.ToString()
            };
        }).ToList();
    }
}