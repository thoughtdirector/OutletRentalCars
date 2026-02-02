using FluentAssertions;
using FluentValidation.Results;
using OutletRentalCars.Application.Queries.SearchVehicles;

namespace OutletRentalCars.UnitTests.Application.Validators;

public class SearchVehiclesQueryValidatorTests
{
    private readonly SearchVehiclesQueryValidator _validator;

    public SearchVehiclesQueryValidatorTests()
    {
        _validator = new SearchVehiclesQueryValidator();
    }

    [Fact]
    public void Validate_WithValidQuery_ShouldPass()
    {
        // Arrange
        SearchVehiclesQuery query = new(
            Guid.NewGuid(),
            Guid.NewGuid(),
            DateTime.UtcNow.AddDays(1),
            DateTime.UtcNow.AddDays(3));

        // Act
        ValidationResult result = _validator.Validate(query);

        // Assert
        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void Validate_WithEmptyPickupLocationId_ShouldFail()
    {
        // Arrange
        SearchVehiclesQuery query = new(
            Guid.Empty,
            Guid.NewGuid(),
            DateTime.UtcNow.AddDays(1),
            DateTime.UtcNow.AddDays(3));

        // Act
        ValidationResult result = _validator.Validate(query);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "PickupLocationId");
    }

    [Fact]
    public void Validate_WithEmptyReturnLocationId_ShouldFail()
    {
        // Arrange
        SearchVehiclesQuery query = new(
            Guid.NewGuid(),
            Guid.Empty,
            DateTime.UtcNow.AddDays(1),
            DateTime.UtcNow.AddDays(3));

        // Act
        ValidationResult result = _validator.Validate(query);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "ReturnLocationId");
    }

    [Fact]
    public void Validate_WithPickupDateInPast_ShouldFail()
    {
        // Arrange
        SearchVehiclesQuery query = new(
            Guid.NewGuid(),
            Guid.NewGuid(),
            DateTime.UtcNow.AddDays(-1),
            DateTime.UtcNow.AddDays(3));

        // Act
        ValidationResult result = _validator.Validate(query);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "PickupDate");
    }

    [Fact]
    public void Validate_WithReturnDateBeforePickupDate_ShouldFail()
    {
        // Arrange
        SearchVehiclesQuery query = new(
            Guid.NewGuid(),
            Guid.NewGuid(),
            DateTime.UtcNow.AddDays(3),
            DateTime.UtcNow.AddDays(1));

        // Act
        ValidationResult result = _validator.Validate(query);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "ReturnDate");
    }

    [Fact]
    public void Validate_WithSamePickupAndReturnDate_ShouldFail()
    {
        // Arrange
        DateTime sameDate = DateTime.UtcNow.AddDays(1);
        SearchVehiclesQuery query = new(
            Guid.NewGuid(),
            Guid.NewGuid(),
            sameDate,
            sameDate);

        // Act
        ValidationResult result = _validator.Validate(query);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "ReturnDate");
    }
}
