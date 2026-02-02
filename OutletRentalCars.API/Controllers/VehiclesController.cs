using MediatR;
using Microsoft.AspNetCore.Mvc;
using OutletRentalCars.Application.DTOs;
using OutletRentalCars.Application.Queries.SearchVehicles;
namespace OutletRentalCars.API.Controllers;
[ApiController]
[Route("api/[controller]")]
public class VehiclesController(
    IMediator mediator,
    ILogger<VehiclesController> logger) : ControllerBase
{
    private readonly IMediator _mediator = mediator;
    private readonly ILogger<VehiclesController> _logger = logger;
    [HttpPost("search")]
    [ProducesResponseType(typeof(List<VehicleDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> SearchVehicles(
        [FromBody] SearchVehiclesRequest request,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation(
            "Searching vehicles at location {LocationId} from {PickupDate} to {ReturnDate}",
            request.PickupLocationId,
            request.PickupDate,
            request.ReturnDate);

        SearchVehiclesQuery query = new(
            request.PickupLocationId,
            request.ReturnLocationId,
            request.PickupDate,
            request.ReturnDate);
        List<VehicleDto> vehicles = await _mediator.Send(query, cancellationToken);
        
        if (vehicles.Count == 0)
        {
            _logger.LogWarning("No vehicles found for the specified criteria");
            return NotFound(new { message = "No vehicles available for the specified criteria" });
        }

        _logger.LogInformation("Found {Count} vehicles", vehicles.Count);
        return Ok(vehicles);
    }
}
public record SearchVehiclesRequest(
    Guid PickupLocationId,
    Guid ReturnLocationId,
    DateTime PickupDate,
    DateTime ReturnDate);