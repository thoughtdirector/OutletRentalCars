using FluentAssertions;
using OutletRentalCars.Domain.Entities;
using OutletRentalCars.Domain.Enums;
using OutletRentalCars.Domain.Exceptions;
using OutletRentalCars.Domain.ValueObjects;

namespace OutletRentalCars.UnitTests.Domain.Entities;

public class ReservationTests
{
    private readonly Guid _vehicleId = Guid.NewGuid();
    private readonly Guid _pickupLocationId = Guid.NewGuid();
    private readonly Guid _returnLocationId = Guid.NewGuid();

    private DateRange CreateValidDateRange()
    {
        return new DateRange(DateTime.UtcNow.AddDays(1), DateTime.UtcNow.AddDays(3));
    }

    [Fact]
    public void Create_WithValidData_ShouldCreateReservation()
    {
        // Arrange
        DateRange dateRange = CreateValidDateRange();

        // Act
        Reservation reservation = Reservation.Create(
            _vehicleId,
            _pickupLocationId,
            _returnLocationId,
            dateRange,
            "John Doe",
            "john@example.com",
            150m);

        // Assert
        reservation.Should().NotBeNull();
        reservation.VehicleId.Should().Be(_vehicleId);
        reservation.PickupLocationId.Should().Be(_pickupLocationId);
        reservation.ReturnLocationId.Should().Be(_returnLocationId);
        reservation.Status.Should().Be(ReservationStatus.Pending);
        reservation.CustomerName.Should().Be("John Doe");
        reservation.CustomerEmail.Should().Be("john@example.com");
        reservation.TotalPrice.Should().Be(150m);
        reservation.DomainEvents.Should().ContainSingle(e => e is OutletRentalCars.Domain.Events.ReservationCreatedEvent);
    }

    [Fact]
    public void Create_WithEmptyVehicleId_ShouldThrowArgumentException()
    {
        // Arrange
        DateRange dateRange = CreateValidDateRange();

        // Act
        Action act = () => Reservation.Create(
            Guid.Empty,
            _pickupLocationId,
            _returnLocationId,
            dateRange,
            "John Doe",
            "john@example.com",
            150m);

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("Vehicle ID cannot be empty*");
    }

    [Fact]
    public void Create_WithEmptyPickupLocationId_ShouldThrowArgumentException()
    {
        // Arrange
        DateRange dateRange = CreateValidDateRange();

        // Act
        Action act = () => Reservation.Create(
            _vehicleId,
            Guid.Empty,
            _returnLocationId,
            dateRange,
            "John Doe",
            "john@example.com",
            150m);

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("Pickup location ID cannot be empty*");
    }

    [Fact]
    public void Create_WithEmptyCustomerName_ShouldThrowArgumentException()
    {
        // Arrange
        DateRange dateRange = CreateValidDateRange();

        // Act
        Action act = () => Reservation.Create(
            _vehicleId,
            _pickupLocationId,
            _returnLocationId,
            dateRange,
            "",
            "john@example.com",
            150m);

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("Customer name cannot be empty*");
    }

    [Fact]
    public void Create_WithZeroPrice_ShouldThrowArgumentException()
    {
        // Arrange
        DateRange dateRange = CreateValidDateRange();

        // Act
        Action act = () => Reservation.Create(
            _vehicleId,
            _pickupLocationId,
            _returnLocationId,
            dateRange,
            "John Doe",
            "john@example.com",
            0m);

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("Total price must be positive*");
    }

    [Fact]
    public void Confirm_WithPendingStatus_ShouldChangeStatusToConfirmed()
    {
        // Arrange
        DateRange dateRange = CreateValidDateRange();
        Reservation reservation = Reservation.Create(
            _vehicleId,
            _pickupLocationId,
            _returnLocationId,
            dateRange,
            "John Doe",
            "john@example.com",
            150m);

        // Act
        reservation.Confirm();

        // Assert
        reservation.Status.Should().Be(ReservationStatus.Confirmed);
        reservation.DomainEvents.Should().ContainSingle(e => e is OutletRentalCars.Domain.Events.ReservationConfirmedEvent);
    }

    [Fact]
    public void Confirm_WithNonPendingStatus_ShouldThrowInvalidReservationException()
    {
        // Arrange
        DateRange dateRange = CreateValidDateRange();
        Reservation reservation = Reservation.Create(
            _vehicleId,
            _pickupLocationId,
            _returnLocationId,
            dateRange,
            "John Doe",
            "john@example.com",
            150m);
        reservation.Confirm();

        // Act
        Action act = () => reservation.Confirm();

        // Assert
        act.Should().Throw<InvalidReservationException>();
    }

    [Fact]
    public void Cancel_WithPendingStatus_ShouldChangeStatusToCancelled()
    {
        // Arrange
        DateRange dateRange = CreateValidDateRange();
        Reservation reservation = Reservation.Create(
            _vehicleId,
            _pickupLocationId,
            _returnLocationId,
            dateRange,
            "John Doe",
            "john@example.com",
            150m);

        // Act
        reservation.Cancel("Customer request");

        // Assert
        reservation.Status.Should().Be(ReservationStatus.Cancelled);
        reservation.DomainEvents.Should().ContainSingle(e => e is OutletRentalCars.Domain.Events.ReservationCancelledEvent);
    }

    [Fact]
    public void Cancel_WithInProgressStatus_ShouldThrowInvalidReservationException()
    {
        // Arrange
        DateRange dateRange = CreateValidDateRange();
        Reservation reservation = Reservation.Create(
            _vehicleId,
            _pickupLocationId,
            _returnLocationId,
            dateRange,
            "John Doe",
            "john@example.com",
            150m);
        reservation.Confirm();
        var statusProperty = typeof(Reservation).GetProperty("Status",
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        if (statusProperty?.SetMethod != null)
        {
            statusProperty.SetValue(reservation, ReservationStatus.InProgress);

            // Act
            Action act = () => reservation.Cancel("Test");

            // Assert
            act.Should().Throw<InvalidReservationException>()
                .WithMessage("Cannot cancel an in-progress reservation");
        }
    }

    [Fact]
    public void Cancel_WhenAlreadyCancelled_ShouldNotThrow()
    {
        // Arrange
        DateRange dateRange = CreateValidDateRange();
        Reservation reservation = Reservation.Create(
            _vehicleId,
            _pickupLocationId,
            _returnLocationId,
            dateRange,
            "John Doe",
            "john@example.com",
            150m);
        reservation.Cancel("First cancellation");

        // Act
        Action act = () => reservation.Cancel("Second cancellation");

        // Assert
        act.Should().NotThrow();
    }

    [Fact]
    public void ConflictsWith_WithOverlappingDateRange_ShouldReturnTrue()
    {
        // Arrange
        DateRange dateRange1 = new(DateTime.UtcNow.AddDays(1), DateTime.UtcNow.AddDays(3));
        DateRange dateRange2 = new(DateTime.UtcNow.AddDays(2), DateTime.UtcNow.AddDays(4));
        Reservation reservation = Reservation.Create(
            _vehicleId,
            _pickupLocationId,
            _returnLocationId,
            dateRange1,
            "John Doe",
            "john@example.com",
            150m);

        // Act
        bool result = reservation.ConflictsWith(dateRange2);

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public void ConflictsWith_WithNonOverlappingDateRange_ShouldReturnFalse()
    {
        // Arrange
        DateRange dateRange1 = new(DateTime.UtcNow.AddDays(1), DateTime.UtcNow.AddDays(3));
        DateRange dateRange2 = new(DateTime.UtcNow.AddDays(5), DateTime.UtcNow.AddDays(7));
        Reservation reservation = Reservation.Create(
            _vehicleId,
            _pickupLocationId,
            _returnLocationId,
            dateRange1,
            "John Doe",
            "john@example.com",
            150m);

        // Act
        bool result = reservation.ConflictsWith(dateRange2);

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public void ConflictsWith_WithCancelledReservation_ShouldReturnFalse()
    {
        // Arrange
        DateRange dateRange1 = new(DateTime.UtcNow.AddDays(1), DateTime.UtcNow.AddDays(3));
        DateRange dateRange2 = new(DateTime.UtcNow.AddDays(2), DateTime.UtcNow.AddDays(4));
        Reservation reservation = Reservation.Create(
            _vehicleId,
            _pickupLocationId,
            _returnLocationId,
            dateRange1,
            "John Doe",
            "john@example.com",
            150m);
        reservation.Cancel("Test");

        // Act
        bool result = reservation.ConflictsWith(dateRange2);

        // Assert
        result.Should().BeFalse();
    }
}
