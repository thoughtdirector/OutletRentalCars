using MediatR;

namespace OutletRentalCars.Framework.Events;

public interface IDomainEvent : INotification
{
    Guid EventId { get; }
    DateTime OccurredOn { get; }
}
