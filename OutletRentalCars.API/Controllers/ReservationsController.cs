using MediatR;
using Microsoft.AspNetCore.Mvc;
using OutletRentalCars.Application.Commands.CreateReservation;
using OutletRentalCars.Application.DTOs;
using OutletRentalCars.Application.Queries.GetReservation;
namespace OutletRentalCars.API.Controllers;
[ApiController]
[Route("api/[controller]")]
public class ReservationsController(
    IMediator mediator,
    ILogger<ReservationsController> logger) : ControllerBase
{
    private readonly IMediator _mediator = mediator;
    private readonly ILogger<ReservationsController> _logger = logger;
    [HttpPost]
    [ProducesResponseType(typeof(ReservationDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> CreateReservation(
        [FromBody] CreateReservationRequest request,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation(
            "Creating reservation for vehicle {VehicleId} from {PickupDate} to {ReturnDate}",
            request.VehicleId,
            request.PickupDate,
            request.ReturnDate);

        CreateReservationCommand command = new(
            request.VehicleId,
            request.PickupLocationId,
            request.ReturnLocationId,
            request.PickupDate,
            request.ReturnDate,
            request.CustomerName,
            request.CustomerEmail);
        ReservationDto reservation = await _mediator.Send(command, cancellationToken);
        
        _logger.LogInformation("Reservation {ReservationId} created successfully", reservation.Id);
        
        return CreatedAtAction(
            nameof(GetReservation),
            new { id = reservation.Id },
            reservation);
    }
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ReservationDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetReservation(
        Guid id,
        CancellationToken cancellationToken)
    {
        GetReservationQuery query = new(id);
        ReservationDto reservation = await _mediator.Send(query, cancellationToken);
        return Ok(reservation);
    }
}
public record CreateReservationRequest(
    Guid VehicleId,
    Guid PickupLocationId,
    Guid ReturnLocationId,
    DateTime PickupDate,
    DateTime ReturnDate,
    string CustomerName,
    string CustomerEmail);