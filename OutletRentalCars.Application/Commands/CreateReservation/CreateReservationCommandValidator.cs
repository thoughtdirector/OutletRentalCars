using FluentValidation;
namespace OutletRentalCars.Application.Commands.CreateReservation;
public class CreateReservationCommandValidator : AbstractValidator<CreateReservationCommand>
{
    public CreateReservationCommandValidator()
    {
        RuleFor(x => x.VehicleId)
            .NotEmpty()
            .WithMessage("Vehicle ID is required");
        RuleFor(x => x.PickupLocationId)
            .NotEmpty()
            .WithMessage("Pickup location ID is required");
        RuleFor(x => x.ReturnLocationId)
            .NotEmpty()
            .WithMessage("Return location ID is required");
        RuleFor(x => x.PickupDate)
            .NotEmpty()
            .WithMessage("Pickup date is required")
            .GreaterThanOrEqualTo(DateTime.UtcNow.AddHours(-1))
            .WithMessage("Pickup date cannot be in the past");
        RuleFor(x => x.ReturnDate)
            .NotEmpty()
            .WithMessage("Return date is required")
            .GreaterThan(x => x.PickupDate)
            .WithMessage("Return date must be after pickup date");
        RuleFor(x => x.CustomerName)
            .NotEmpty()
            .WithMessage("Customer name is required")
            .MaximumLength(200)
            .WithMessage("Customer name cannot exceed 200 characters");
        RuleFor(x => x.CustomerEmail)
            .NotEmpty()
            .WithMessage("Customer email is required")
            .EmailAddress()
            .WithMessage("Invalid email format");
    }
}