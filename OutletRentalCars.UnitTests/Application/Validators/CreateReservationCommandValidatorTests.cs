using FluentAssertions;
using FluentValidation.Results;
using OutletRentalCars.Application.Commands.CreateReservation;

namespace OutletRentalCars.UnitTests.Application.Validators;

public class CreateReservationCommandValidatorTests
{
    private readonly CreateReservationCommandValidator _validator;

    public CreateReservationCommandValidatorTests()
    {
        _validator = new CreateReservationCommandValidator();
    }

    [Fact]
    public void Validate_WithValidCommand_ShouldPass()
    {
        // Arrange
        CreateReservationCommand command = new(
            Guid.NewGuid(),
            Guid.NewGuid(),
            Guid.NewGuid(),
            DateTime.UtcNow.AddDays(1),
            DateTime.UtcNow.AddDays(3),
            "John Doe",
            "john@example.com");

        // Act
        ValidationResult result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void Validate_WithEmptyVehicleId_ShouldFail()
    {
        // Arrange
        CreateReservationCommand command = new(
            Guid.Empty,
            Guid.NewGuid(),
            Guid.NewGuid(),
            DateTime.UtcNow.AddDays(1),
            DateTime.UtcNow.AddDays(3),
            "John Doe",
            "john@example.com");

        // Act
        ValidationResult result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "VehicleId");
    }

    [Fact]
    public void Validate_WithEmptyPickupLocationId_ShouldFail()
    {
        // Arrange
        CreateReservationCommand command = new(
            Guid.NewGuid(),
            Guid.Empty,
            Guid.NewGuid(),
            DateTime.UtcNow.AddDays(1),
            DateTime.UtcNow.AddDays(3),
            "John Doe",
            "john@example.com");

        // Act
        ValidationResult result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "PickupLocationId");
    }

    [Fact]
    public void Validate_WithEmptyReturnLocationId_ShouldFail()
    {
        // Arrange
        CreateReservationCommand command = new(
            Guid.NewGuid(),
            Guid.NewGuid(),
            Guid.Empty,
            DateTime.UtcNow.AddDays(1),
            DateTime.UtcNow.AddDays(3),
            "John Doe",
            "john@example.com");

        // Act
        ValidationResult result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "ReturnLocationId");
    }

    [Fact]
    public void Validate_WithPickupDateInPast_ShouldFail()
    {
        // Arrange
        CreateReservationCommand command = new(
            Guid.NewGuid(),
            Guid.NewGuid(),
            Guid.NewGuid(),
            DateTime.UtcNow.AddDays(-1),
            DateTime.UtcNow.AddDays(3),
            "John Doe",
            "john@example.com");

        // Act
        ValidationResult result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "PickupDate");
    }

    [Fact]
    public void Validate_WithReturnDateBeforePickupDate_ShouldFail()
    {
        // Arrange
        CreateReservationCommand command = new(
            Guid.NewGuid(),
            Guid.NewGuid(),
            Guid.NewGuid(),
            DateTime.UtcNow.AddDays(3),
            DateTime.UtcNow.AddDays(1),
            "John Doe",
            "john@example.com");

        // Act
        ValidationResult result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "ReturnDate");
    }

    [Fact]
    public void Validate_WithEmptyCustomerName_ShouldFail()
    {
        // Arrange
        CreateReservationCommand command = new(
            Guid.NewGuid(),
            Guid.NewGuid(),
            Guid.NewGuid(),
            DateTime.UtcNow.AddDays(1),
            DateTime.UtcNow.AddDays(3),
            "",
            "john@example.com");

        // Act
        ValidationResult result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "CustomerName");
    }

    [Fact]
    public void Validate_WithInvalidEmail_ShouldFail()
    {
        // Arrange
        CreateReservationCommand command = new(
            Guid.NewGuid(),
            Guid.NewGuid(),
            Guid.NewGuid(),
            DateTime.UtcNow.AddDays(1),
            DateTime.UtcNow.AddDays(3),
            "John Doe",
            "invalid-email");

        // Act
        ValidationResult result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "CustomerEmail");
    }

    [Fact]
    public void Validate_WithEmptyEmail_ShouldFail()
    {
        // Arrange
        CreateReservationCommand command = new(
            Guid.NewGuid(),
            Guid.NewGuid(),
            Guid.NewGuid(),
            DateTime.UtcNow.AddDays(1),
            DateTime.UtcNow.AddDays(3),
            "John Doe",
            "");

        // Act
        ValidationResult result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "CustomerEmail");
    }

    [Fact]
    public void Validate_WithCustomerNameTooLong_ShouldFail()
    {
        // Arrange
        string longName = new('A', 201);
        CreateReservationCommand command = new(
            Guid.NewGuid(),
            Guid.NewGuid(),
            Guid.NewGuid(),
            DateTime.UtcNow.AddDays(1),
            DateTime.UtcNow.AddDays(3),
            longName,
            "john@example.com");

        // Act
        ValidationResult result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "CustomerName");
    }
}
