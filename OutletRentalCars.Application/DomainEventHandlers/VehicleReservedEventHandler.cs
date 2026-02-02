using MediatR;
using Microsoft.Extensions.Logging;
using OutletRentalCars.Domain.Events;
namespace OutletRentalCars.Application.DomainEventHandlers;
public class VehicleReservedEventHandler : INotificationHandler<VehicleReservedEvent>
{
    private readonly ILogger<VehicleReservedEventHandler> _logger;
    public VehicleReservedEventHandler(ILogger<VehicleReservedEventHandler> logger)
    {
        _logger = logger;
    }
    public Task Handle(VehicleReservedEvent notification, CancellationToken cancellationToken)
    {
        _logger.LogInformation(
            "Vehicle {VehicleId} reserved for reservation {ReservationId} from {StartDate} to {EndDate}",
            notification.VehicleId,
            notification.ReservationId,
            notification.DateRange.StartDate,
            notification.DateRange.EndDate);
        return Task.CompletedTask;
    }
}