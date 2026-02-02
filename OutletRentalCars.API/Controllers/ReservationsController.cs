using MediatR;
using Microsoft.AspNetCore.Mvc;
using OutletRentalCars.Application.Commands.CreateReservation;
using OutletRentalCars.Application.DTOs;
using OutletRentalCars.Application.Queries.GetReservation;
namespace OutletRentalCars.API.Controllers;
[ApiController]
[Route("api/[controller]")]
public class ReservationsController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<ReservationsController> _logger;
    public ReservationsController(IMediator mediator, ILogger<ReservationsController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }
    [HttpPost]
    [ProducesResponseType(typeof(ReservationDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> CreateReservation([FromBody] CreateReservationRequest request)
    {
        var command = new CreateReservationCommand(
            request.VehicleId,
            request.PickupLocationId,
            request.ReturnLocationId,
            request.PickupDate,
            request.ReturnDate,
            request.CustomerName,
            request.CustomerEmail);
        var reservation = await _mediator.Send(command);
        return CreatedAtAction(
            nameof(GetReservation),
            new { id = reservation.Id },
            reservation);
    }
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ReservationDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetReservation(Guid id)
    {
        var query = new GetReservationQuery(id);
        var reservation = await _mediator.Send(query);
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