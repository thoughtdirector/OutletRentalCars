using FluentAssertions;
using OutletRentalCars.Domain.Entities;
using OutletRentalCars.Domain.Enums;
using OutletRentalCars.Domain.Exceptions;
using OutletRentalCars.Domain.ValueObjects;

namespace OutletRentalCars.UnitTests.Domain.Entities;

public class VehicleTests
{
    private readonly Guid _vehicleTypeId = Guid.NewGuid();
    private readonly Guid _locationId = Guid.NewGuid();
    private readonly Guid _marketId = Guid.NewGuid();

    [Fact]
    public void Create_WithValidData_ShouldCreateVehicle()
    {
        // Arrange
        List<Guid> marketIds = [_marketId];

        // Act
        Vehicle vehicle = Vehicle.Create("ABC123", _vehicleTypeId, _locationId, marketIds);

        // Assert
        vehicle.Should().NotBeNull();
        vehicle.LicensePlate.Should().Be("ABC123");
        vehicle.VehicleTypeId.Should().Be(_vehicleTypeId);
        vehicle.CurrentLocationId.Should().Be(_locationId);
        vehicle.Status.Should().Be(VehicleStatus.Available);
        vehicle.EnabledMarketIds.Should().Contain(_marketId);
    }

    [Fact]
    public void Create_WithEmptyLicensePlate_ShouldThrowArgumentException()
    {
        // Arrange
        List<Guid> marketIds = [_marketId];

        // Act
        Action act = () => Vehicle.Create("", _vehicleTypeId, _locationId, marketIds);

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("License plate cannot be empty*");
    }

    [Fact]
    public void Create_WithEmptyVehicleTypeId_ShouldThrowArgumentException()
    {
        // Arrange
        List<Guid> marketIds = [_marketId];

        // Act
        Action act = () => Vehicle.Create("ABC123", Guid.Empty, _locationId, marketIds);

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("Vehicle type ID cannot be empty*");
    }

    [Fact]
    public void Create_WithEmptyLocationId_ShouldThrowArgumentException()
    {
        // Arrange
        List<Guid> marketIds = [_marketId];

        // Act
        Action act = () => Vehicle.Create("ABC123", _vehicleTypeId, Guid.Empty, marketIds);

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("Current location ID cannot be empty*");
    }

    [Fact]
    public void Create_WithEmptyMarketIds_ShouldThrowArgumentException()
    {
        // Arrange & Act
        Action act = () => Vehicle.Create("ABC123", _vehicleTypeId, _locationId, []);

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("Vehicle must be enabled for at least one market*");
    }

    [Fact]
    public void IsEnabledForMarket_WithEnabledMarket_ShouldReturnTrue()
    {
        // Arrange
        List<Guid> marketIds = [_marketId];
        Vehicle vehicle = Vehicle.Create("ABC123", _vehicleTypeId, _locationId, marketIds);

        // Act
        bool result = vehicle.IsEnabledForMarket(_marketId);

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public void IsEnabledForMarket_WithDisabledMarket_ShouldReturnFalse()
    {
        // Arrange
        List<Guid> marketIds = [_marketId];
        Vehicle vehicle = Vehicle.Create("ABC123", _vehicleTypeId, _locationId, marketIds);
        Guid otherMarketId = Guid.NewGuid();

        // Act
        bool result = vehicle.IsEnabledForMarket(otherMarketId);

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public void IsAvailableForDateRange_WithAvailableStatusAndNoConflicts_ShouldReturnTrue()
    {
        // Arrange
        List<Guid> marketIds = [_marketId];
        Vehicle vehicle = Vehicle.Create("ABC123", _vehicleTypeId, _locationId, marketIds);
        DateRange dateRange = new(DateTime.UtcNow.AddDays(1), DateTime.UtcNow.AddDays(3));
        List<Reservation> existingReservations = [];

        // Act
        bool result = vehicle.IsAvailableForDateRange(dateRange, existingReservations);

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public void IsAvailableForDateRange_WithReservedStatus_ShouldReturnFalse()
    {
        // Arrange
        List<Guid> marketIds = [_marketId];
        Vehicle vehicle = Vehicle.Create("ABC123", _vehicleTypeId, _locationId, marketIds);
        vehicle.ChangeStatus(VehicleStatus.Reserved);
        DateRange dateRange = new(DateTime.UtcNow.AddDays(1), DateTime.UtcNow.AddDays(3));
        List<Reservation> existingReservations = [];

        // Act
        bool result = vehicle.IsAvailableForDateRange(dateRange, existingReservations);

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public void IsAvailableForDateRange_WithConflictingReservation_ShouldReturnFalse()
    {
        // Arrange
        List<Guid> marketIds = [_marketId];
        Vehicle vehicle = Vehicle.Create("ABC123", _vehicleTypeId, _locationId, marketIds);
        Guid reservationId = Guid.NewGuid();
        DateRange conflictingRange = new(DateTime.UtcNow.AddDays(1), DateTime.UtcNow.AddDays(3));
        Reservation conflictingReservation = Reservation.Create(
            vehicle.Id,
            _locationId,
            _locationId,
            conflictingRange,
            "Test Customer",
            "test@example.com",
            100m);
        DateRange requestedRange = new(DateTime.UtcNow.AddDays(2), DateTime.UtcNow.AddDays(4));
        List<Reservation> existingReservations = [conflictingReservation];

        // Act
        bool result = vehicle.IsAvailableForDateRange(requestedRange, existingReservations);

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public void IsAvailableForDateRange_WithCancelledReservation_ShouldReturnTrue()
    {
        // Arrange
        List<Guid> marketIds = [_marketId];
        Vehicle vehicle = Vehicle.Create("ABC123", _vehicleTypeId, _locationId, marketIds);
        DateRange conflictingRange = new(DateTime.UtcNow.AddDays(1), DateTime.UtcNow.AddDays(3));
        Reservation cancelledReservation = Reservation.Create(
            vehicle.Id,
            _locationId,
            _locationId,
            conflictingRange,
            "Test Customer",
            "test@example.com",
            100m);
        cancelledReservation.Cancel("Test cancellation");
        DateRange requestedRange = new(DateTime.UtcNow.AddDays(2), DateTime.UtcNow.AddDays(4));
        List<Reservation> existingReservations = [cancelledReservation];

        // Act
        bool result = vehicle.IsAvailableForDateRange(requestedRange, existingReservations);

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public void Reserve_WithAvailableVehicle_ShouldChangeStatusToReserved()
    {
        // Arrange
        List<Guid> marketIds = [_marketId];
        Vehicle vehicle = Vehicle.Create("ABC123", _vehicleTypeId, _locationId, marketIds);
        Guid reservationId = Guid.NewGuid();
        DateRange dateRange = new(DateTime.UtcNow.AddDays(1), DateTime.UtcNow.AddDays(3));

        // Act
        vehicle.Reserve(reservationId, dateRange);

        // Assert
        vehicle.Status.Should().Be(VehicleStatus.Reserved);
        vehicle.DomainEvents.Should().ContainSingle(e => e is OutletRentalCars.Domain.Events.VehicleReservedEvent);
    }

    [Fact]
    public void Reserve_WithReservedVehicle_ShouldThrowVehicleNotAvailableException()
    {
        // Arrange
        List<Guid> marketIds = [_marketId];
        Vehicle vehicle = Vehicle.Create("ABC123", _vehicleTypeId, _locationId, marketIds);
        vehicle.ChangeStatus(VehicleStatus.Reserved);
        Guid reservationId = Guid.NewGuid();
        DateRange dateRange = new(DateTime.UtcNow.AddDays(1), DateTime.UtcNow.AddDays(3));

        // Act
        Action act = () => vehicle.Reserve(reservationId, dateRange);

        // Assert
        act.Should().Throw<VehicleNotAvailableException>();
    }

    [Fact]
    public void Release_WithReservedVehicle_ShouldChangeStatusToAvailable()
    {
        // Arrange
        List<Guid> marketIds = [_marketId];
        Vehicle vehicle = Vehicle.Create("ABC123", _vehicleTypeId, _locationId, marketIds);
        vehicle.ChangeStatus(VehicleStatus.Reserved);

        // Act
        vehicle.Release();

        // Assert
        vehicle.Status.Should().Be(VehicleStatus.Available);
    }

    [Fact]
    public void Release_WithAvailableVehicle_ShouldNotChangeStatus()
    {
        // Arrange
        List<Guid> marketIds = [_marketId];
        Vehicle vehicle = Vehicle.Create("ABC123", _vehicleTypeId, _locationId, marketIds);

        // Act
        vehicle.Release();

        // Assert
        vehicle.Status.Should().Be(VehicleStatus.Available);
    }

    [Fact]
    public void ChangeStatus_WithDifferentStatus_ShouldUpdateStatus()
    {
        // Arrange
        List<Guid> marketIds = [_marketId];
        Vehicle vehicle = Vehicle.Create("ABC123", _vehicleTypeId, _locationId, marketIds);

        // Act
        vehicle.ChangeStatus(VehicleStatus.Reserved);

        // Assert
        vehicle.Status.Should().Be(VehicleStatus.Reserved);
    }

    [Fact]
    public void ChangeStatus_WithSameStatus_ShouldNotUpdate()
    {
        // Arrange
        List<Guid> marketIds = [_marketId];
        Vehicle vehicle = Vehicle.Create("ABC123", _vehicleTypeId, _locationId, marketIds);
        DateTime originalUpdatedAt = vehicle.UpdatedAt;
        System.Threading.Thread.Sleep(10);

        // Act
        vehicle.ChangeStatus(VehicleStatus.Available);

        // Assert
        vehicle.UpdatedAt.Should().Be(originalUpdatedAt);
    }
}
