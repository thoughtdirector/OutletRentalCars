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
        List<Guid> marketIds = [_marketId];
        Vehicle vehicle = Vehicle.Create("ABC123", _vehicleTypeId, _locationId, marketIds);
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
        List<Guid> marketIds = [_marketId];
        Action act = () => Vehicle.Create("", _vehicleTypeId, _locationId, marketIds);
        act.Should().Throw<ArgumentException>()
            .WithMessage("License plate cannot be empty*");
    }
    [Fact]
    public void Create_WithEmptyVehicleTypeId_ShouldThrowArgumentException()
    {
        List<Guid> marketIds = [_marketId];
        Action act = () => Vehicle.Create("ABC123", Guid.Empty, _locationId, marketIds);
        act.Should().Throw<ArgumentException>()
            .WithMessage("Vehicle type ID cannot be empty*");
    }
    [Fact]
    public void Create_WithEmptyLocationId_ShouldThrowArgumentException()
    {
        List<Guid> marketIds = [_marketId];
        Action act = () => Vehicle.Create("ABC123", _vehicleTypeId, Guid.Empty, marketIds);
        act.Should().Throw<ArgumentException>()
            .WithMessage("Current location ID cannot be empty*");
    }
    [Fact]
    public void Create_WithEmptyMarketIds_ShouldThrowArgumentException()
    {
        Action act = () => Vehicle.Create("ABC123", _vehicleTypeId, _locationId, []);
        act.Should().Throw<ArgumentException>()
            .WithMessage("Vehicle must be enabled for at least one market*");
    }
    [Fact]
    public void IsEnabledForMarket_WithEnabledMarket_ShouldReturnTrue()
    {
        List<Guid> marketIds = [_marketId];
        Vehicle vehicle = Vehicle.Create("ABC123", _vehicleTypeId, _locationId, marketIds);
        bool result = vehicle.IsEnabledForMarket(_marketId);
        result.Should().BeTrue();
    }
    [Fact]
    public void IsEnabledForMarket_WithDisabledMarket_ShouldReturnFalse()
    {
        List<Guid> marketIds = [_marketId];
        Vehicle vehicle = Vehicle.Create("ABC123", _vehicleTypeId, _locationId, marketIds);
        Guid otherMarketId = Guid.NewGuid();
        bool result = vehicle.IsEnabledForMarket(otherMarketId);
        result.Should().BeFalse();
    }
    [Fact]
    public void IsAvailableForDateRange_WithAvailableStatusAndNoConflicts_ShouldReturnTrue()
    {
        List<Guid> marketIds = [_marketId];
        Vehicle vehicle = Vehicle.Create("ABC123", _vehicleTypeId, _locationId, marketIds);
        DateRange dateRange = new(DateTime.UtcNow.AddDays(1), DateTime.UtcNow.AddDays(3));
        List<Reservation> existingReservations = [];
        bool result = vehicle.IsAvailableForDateRange(dateRange, existingReservations);
        result.Should().BeTrue();
    }
    [Fact]
    public void IsAvailableForDateRange_WithReservedStatus_ShouldReturnFalse()
    {
        List<Guid> marketIds = [_marketId];
        Vehicle vehicle = Vehicle.Create("ABC123", _vehicleTypeId, _locationId, marketIds);
        vehicle.ChangeStatus(VehicleStatus.Reserved);
        DateRange dateRange = new(DateTime.UtcNow.AddDays(1), DateTime.UtcNow.AddDays(3));
        List<Reservation> existingReservations = [];
        bool result = vehicle.IsAvailableForDateRange(dateRange, existingReservations);
        result.Should().BeFalse();
    }
    [Fact]
    public void IsAvailableForDateRange_WithConflictingReservation_ShouldReturnFalse()
    {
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
        bool result = vehicle.IsAvailableForDateRange(requestedRange, existingReservations);
        result.Should().BeFalse();
    }
    [Fact]
    public void IsAvailableForDateRange_WithCancelledReservation_ShouldReturnTrue()
    {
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
        bool result = vehicle.IsAvailableForDateRange(requestedRange, existingReservations);
        result.Should().BeTrue();
    }
    [Fact]
    public void Reserve_WithAvailableVehicle_ShouldChangeStatusToReserved()
    {
        List<Guid> marketIds = [_marketId];
        Vehicle vehicle = Vehicle.Create("ABC123", _vehicleTypeId, _locationId, marketIds);
        Guid reservationId = Guid.NewGuid();
        DateRange dateRange = new(DateTime.UtcNow.AddDays(1), DateTime.UtcNow.AddDays(3));
        vehicle.Reserve(reservationId, dateRange);
        vehicle.Status.Should().Be(VehicleStatus.Reserved);
        vehicle.DomainEvents.Should().ContainSingle(e => e is OutletRentalCars.Domain.Events.VehicleReservedEvent);
    }
    [Fact]
    public void Reserve_WithReservedVehicle_ShouldThrowVehicleNotAvailableException()
    {
        List<Guid> marketIds = [_marketId];
        Vehicle vehicle = Vehicle.Create("ABC123", _vehicleTypeId, _locationId, marketIds);
        vehicle.ChangeStatus(VehicleStatus.Reserved);
        Guid reservationId = Guid.NewGuid();
        DateRange dateRange = new(DateTime.UtcNow.AddDays(1), DateTime.UtcNow.AddDays(3));
        Action act = () => vehicle.Reserve(reservationId, dateRange);
        act.Should().Throw<VehicleNotAvailableException>();
    }
    [Fact]
    public void Release_WithReservedVehicle_ShouldChangeStatusToAvailable()
    {
        List<Guid> marketIds = [_marketId];
        Vehicle vehicle = Vehicle.Create("ABC123", _vehicleTypeId, _locationId, marketIds);
        vehicle.ChangeStatus(VehicleStatus.Reserved);
        vehicle.Release();
        vehicle.Status.Should().Be(VehicleStatus.Available);
    }
    [Fact]
    public void Release_WithAvailableVehicle_ShouldNotChangeStatus()
    {
        List<Guid> marketIds = [_marketId];
        Vehicle vehicle = Vehicle.Create("ABC123", _vehicleTypeId, _locationId, marketIds);
        vehicle.Release();
        vehicle.Status.Should().Be(VehicleStatus.Available);
    }
    [Fact]
    public void ChangeStatus_WithDifferentStatus_ShouldUpdateStatus()
    {
        List<Guid> marketIds = [_marketId];
        Vehicle vehicle = Vehicle.Create("ABC123", _vehicleTypeId, _locationId, marketIds);
        vehicle.ChangeStatus(VehicleStatus.Reserved);
        vehicle.Status.Should().Be(VehicleStatus.Reserved);
    }
    [Fact]
    public void ChangeStatus_WithSameStatus_ShouldNotUpdate()
    {
        List<Guid> marketIds = [_marketId];
        Vehicle vehicle = Vehicle.Create("ABC123", _vehicleTypeId, _locationId, marketIds);
        DateTime originalUpdatedAt = vehicle.UpdatedAt;
        System.Threading.Thread.Sleep(10);
        vehicle.ChangeStatus(VehicleStatus.Available);
        vehicle.UpdatedAt.Should().Be(originalUpdatedAt);
    }
}
