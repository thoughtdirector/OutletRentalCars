using OutletRentalCars.Application.DTOs;
using OutletRentalCars.Framework.CQRS;
namespace OutletRentalCars.Application.Queries.GetReservation;
public record GetReservationQuery(Guid ReservationId) : IQuery<ReservationDto>;