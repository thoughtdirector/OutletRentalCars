using FluentValidation;
namespace OutletRentalCars.Application.Queries.SearchVehicles;
public class SearchVehiclesQueryValidator : AbstractValidator<SearchVehiclesQuery>
{
    public SearchVehiclesQueryValidator()
    {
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
    }
}