using OutletRentalCars.Application.DTOs;
using OutletRentalCars.Framework.CQRS;
namespace OutletRentalCars.Application.Commands.CreateReservation;
public record CreateReservationCommand(
    Guid VehicleId,
    Guid PickupLocationId,
    Guid ReturnLocationId,
    DateTime PickupDate,
    DateTime ReturnDate,
    string CustomerName,
    string CustomerEmail
) : ICommand<ReservationDto>;