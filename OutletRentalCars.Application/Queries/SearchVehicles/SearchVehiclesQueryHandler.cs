using OutletRentalCars.Application.DTOs;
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
        var pickupLocation = await _locationRepository.GetByIdAsync(query.PickupLocationId, cancellationToken);
        if (pickupLocation is null)
        {
            _logger.LogWarning("Pickup location {LocationId} not found", query.PickupLocationId);
            throw new KeyNotFoundException($"Pickup location {query.PickupLocationId} not found");
        }

        var dateRange = new DateRange(query.PickupDate, query.ReturnDate);
        var vehicles = await _vehicleRepository.GetAvailableVehiclesAsync(
            query.PickupLocationId,
            pickupLocation.MarketId,
            cancellationToken);

        var vehiclesList = vehicles.ToList();
        if (vehiclesList.Count == 0)
        {
            _logger.LogInformation("No vehicles found at location {LocationId}", query.PickupLocationId);
            return [];
        }

        var availableVehicles = vehiclesList
            .Where(v => v.Status == VehicleStatus.Available)
            .ToList();

        if (availableVehicles.Count == 0)
        {
            _logger.LogInformation("No available vehicles found at location {LocationId}", query.PickupLocationId);
            return [];
        }

        var vehicleIds = availableVehicles.Select(v => v.Id).ToList();
        var activeReservations = await _reservationRepository.GetConflictingReservationsAsync(
            vehicleIds,
            dateRange,
            cancellationToken);

        var activeReservationsList = activeReservations.ToList();
        var availableWithoutConflicts = availableVehicles
            .Where(v => v.IsAvailableForDateRange(dateRange, activeReservationsList))
            .ToList();

        if (availableWithoutConflicts.Count == 0)
        {
            _logger.LogInformation(
                "No vehicles available without conflicts for date range {StartDate} to {EndDate}",
                dateRange.StartDate,
                dateRange.EndDate);
            return [];
        }

        var vehicleTypeIds = availableWithoutConflicts
            .Select(v => v.VehicleTypeId)
            .Distinct()
            .ToList();

        var vehicleTypes = new Dictionary<Guid, Domain.Entities.VehicleType>();
        foreach (var typeId in vehicleTypeIds)
        {
            var type = await _vehicleTypeRepository.GetByIdAsync(typeId, cancellationToken);
            if (type is not null)
                vehicleTypes[typeId] = type;
        }
        var result = availableWithoutConflicts.Select(v =>
        {
            var vehicleType = vehicleTypes.GetValueOrDefault(v.VehicleTypeId);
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
        return result;
    }
}