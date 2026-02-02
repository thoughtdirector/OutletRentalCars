using OutletRentalCars.Application.DTOs;
using OutletRentalCars.Domain.Enums;
using OutletRentalCars.Domain.Interfaces;
using OutletRentalCars.Domain.ValueObjects;
using OutletRentalCars.Framework.CQRS;
namespace OutletRentalCars.Application.Queries.SearchVehicles;
public class SearchVehiclesQueryHandler : IQueryHandler<SearchVehiclesQuery, List<VehicleDto>>
{
    private readonly IVehicleRepository _vehicleRepository;
    private readonly IReservationRepository _reservationRepository;
    private readonly ILocationRepository _locationRepository;
    private readonly IVehicleTypeRepository _vehicleTypeRepository;
    public SearchVehiclesQueryHandler(
        IVehicleRepository vehicleRepository,
        IReservationRepository reservationRepository,
        ILocationRepository locationRepository,
        IVehicleTypeRepository vehicleTypeRepository)
    {
        _vehicleRepository = vehicleRepository;
        _reservationRepository = reservationRepository;
        _locationRepository = locationRepository;
        _vehicleTypeRepository = vehicleTypeRepository;
    }
    public async Task<List<VehicleDto>> Handle(
        SearchVehiclesQuery query,
        CancellationToken cancellationToken)
    {
        var pickupLocation = await _locationRepository.GetByIdAsync(query.PickupLocationId, cancellationToken);
        if (pickupLocation == null)
            throw new KeyNotFoundException($"Pickup location {query.PickupLocationId} not found");
        var dateRange = new DateRange(query.PickupDate, query.ReturnDate);
        var vehicles = await _vehicleRepository.GetAvailableVehiclesAsync(
            query.PickupLocationId,
            pickupLocation.MarketId,
            cancellationToken);
        if (!vehicles.Any())
            return new List<VehicleDto>();
        var availableVehicles = vehicles
            .Where(v => v.Status == VehicleStatus.Available)
            .ToList();
        if (!availableVehicles.Any())
            return new List<VehicleDto>();
        var vehicleIds = availableVehicles.Select(v => v.Id).ToList();
        var activeReservations = await _reservationRepository.GetConflictingReservationsAsync(
            vehicleIds,
            dateRange,
            cancellationToken);
        var availableWithoutConflicts = availableVehicles
            .Where(v => v.IsAvailableForDateRange(dateRange, activeReservations.ToList()))
            .ToList();
        if (!availableWithoutConflicts.Any())
            return new List<VehicleDto>();
        var vehicleTypeIds = availableWithoutConflicts.Select(v => v.VehicleTypeId).Distinct().ToList();
        var vehicleTypes = new Dictionary<Guid, Domain.Entities.VehicleType>();
        foreach (var typeId in vehicleTypeIds)
        {
            var type = await _vehicleTypeRepository.GetByIdAsync(typeId, cancellationToken);
            if (type != null)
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