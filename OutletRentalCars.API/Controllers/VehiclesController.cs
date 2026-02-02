using MediatR;
using Microsoft.AspNetCore.Mvc;
using OutletRentalCars.Application.DTOs;
using OutletRentalCars.Application.Queries.SearchVehicles;
namespace OutletRentalCars.API.Controllers;
[ApiController]
[Route("api/[controller]")]
public class VehiclesController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<VehiclesController> _logger;
    public VehiclesController(IMediator mediator, ILogger<VehiclesController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }
    [HttpPost("search")]
    [ProducesResponseType(typeof(List<VehicleDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> SearchVehicles([FromBody] SearchVehiclesRequest request)
    {
        var query = new SearchVehiclesQuery(
            request.PickupLocationId,
            request.ReturnLocationId,
            request.PickupDate,
            request.ReturnDate);
        var vehicles = await _mediator.Send(query);
        if (!vehicles.Any())
            return NotFound(new { message = "No vehicles available for the specified criteria" });
        return Ok(vehicles);
    }
}
public record SearchVehiclesRequest(
    Guid PickupLocationId,
    Guid ReturnLocationId,
    DateTime PickupDate,
    DateTime ReturnDate);