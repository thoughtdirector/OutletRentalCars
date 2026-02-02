using OutletRentalCars.Application.DTOs;
using OutletRentalCars.Framework.CQRS;
namespace OutletRentalCars.Application.Queries.SearchVehicles;
public record SearchVehiclesQuery(
    Guid PickupLocationId,
    Guid ReturnLocationId,
    DateTime PickupDate,
    DateTime ReturnDate
) : IQuery<List<VehicleDto>>;