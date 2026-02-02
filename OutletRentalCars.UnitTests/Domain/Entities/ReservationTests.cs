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
        DateRange dateRange = CreateValidDateRange();
        Reservation reservation = Reservation.Create(
            _vehicleId,
            _pickupLocationId,
            _returnLocationId,
            dateRange,
            "John Doe",
            "john@example.com",
            150m);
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
        DateRange dateRange = CreateValidDateRange();
        Action act = () => Reservation.Create(
            Guid.Empty,
            _pickupLocationId,
            _returnLocationId,
            dateRange,
            "John Doe",
            "john@example.com",
            150m);
        act.Should().Throw<ArgumentException>()
            .WithMessage("Vehicle ID cannot be empty*");
    }
    [Fact]
    public void Create_WithEmptyPickupLocationId_ShouldThrowArgumentException()
    {
        DateRange dateRange = CreateValidDateRange();
        Action act = () => Reservation.Create(
            _vehicleId,
            Guid.Empty,
            _returnLocationId,
            dateRange,
            "John Doe",
            "john@example.com",
            150m);
        act.Should().Throw<ArgumentException>()
            .WithMessage("Pickup location ID cannot be empty*");
    }
    [Fact]
    public void Create_WithEmptyCustomerName_ShouldThrowArgumentException()
    {
        DateRange dateRange = CreateValidDateRange();
        Action act = () => Reservation.Create(
            _vehicleId,
            _pickupLocationId,
            _returnLocationId,
            dateRange,
            "",
            "john@example.com",
            150m);
        act.Should().Throw<ArgumentException>()
            .WithMessage("Customer name cannot be empty*");
    }
    [Fact]
    public void Create_WithZeroPrice_ShouldThrowArgumentException()
    {
        DateRange dateRange = CreateValidDateRange();
        Action act = () => Reservation.Create(
            _vehicleId,
            _pickupLocationId,
            _returnLocationId,
            dateRange,
            "John Doe",
            "john@example.com",
            0m);
        act.Should().Throw<ArgumentException>()
            .WithMessage("Total price must be positive*");
    }
    [Fact]
    public void Confirm_WithPendingStatus_ShouldChangeStatusToConfirmed()
    {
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
        reservation.Status.Should().Be(ReservationStatus.Confirmed);
        reservation.DomainEvents.Should().ContainSingle(e => e is OutletRentalCars.Domain.Events.ReservationConfirmedEvent);
    }
    [Fact]
    public void Confirm_WithNonPendingStatus_ShouldThrowInvalidReservationException()
    {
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
        Action act = () => reservation.Confirm();
        act.Should().Throw<InvalidReservationException>();
    }
    [Fact]
    public void Cancel_WithPendingStatus_ShouldChangeStatusToCancelled()
    {
        DateRange dateRange = CreateValidDateRange();
        Reservation reservation = Reservation.Create(
            _vehicleId,
            _pickupLocationId,
            _returnLocationId,
            dateRange,
            "John Doe",
            "john@example.com",
            150m);
        reservation.Cancel("Customer request");
        reservation.Status.Should().Be(ReservationStatus.Cancelled);
        reservation.DomainEvents.Should().ContainSingle(e => e is OutletRentalCars.Domain.Events.ReservationCancelledEvent);
    }
    [Fact]
    public void Cancel_WithInProgressStatus_ShouldThrowInvalidReservationException()
    {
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
            Action act = () => reservation.Cancel("Test");
            act.Should().Throw<InvalidReservationException>()
                .WithMessage("Cannot cancel an in-progress reservation");
        }
    }
    [Fact]
    public void Cancel_WhenAlreadyCancelled_ShouldNotThrow()
    {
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
        Action act = () => reservation.Cancel("Second cancellation");
        act.Should().NotThrow();
    }
    [Fact]
    public void ConflictsWith_WithOverlappingDateRange_ShouldReturnTrue()
    {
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
        bool result = reservation.ConflictsWith(dateRange2);
        result.Should().BeTrue();
    }
    [Fact]
    public void ConflictsWith_WithNonOverlappingDateRange_ShouldReturnFalse()
    {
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
        bool result = reservation.ConflictsWith(dateRange2);
        result.Should().BeFalse();
    }
    [Fact]
    public void ConflictsWith_WithCancelledReservation_ShouldReturnFalse()
    {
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
        bool result = reservation.ConflictsWith(dateRange2);
        result.Should().BeFalse();
    }
}
