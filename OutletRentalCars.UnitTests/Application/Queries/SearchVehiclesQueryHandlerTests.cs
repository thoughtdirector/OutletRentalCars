using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using OutletRentalCars.Application.DTOs;
using OutletRentalCars.Application.Queries.SearchVehicles;
using OutletRentalCars.Domain.Entities;
using OutletRentalCars.Domain.Enums;
using OutletRentalCars.Domain.Interfaces;
using OutletRentalCars.Domain.ValueObjects;

namespace OutletRentalCars.UnitTests.Application.Queries;

public class SearchVehiclesQueryHandlerTests
{
    private readonly Mock<IVehicleRepository> _vehicleRepositoryMock;
    private readonly Mock<IReservationRepository> _reservationRepositoryMock;
    private readonly Mock<ILocationRepository> _locationRepositoryMock;
    private readonly Mock<IVehicleTypeRepository> _vehicleTypeRepositoryMock;
    private readonly Mock<ILogger<SearchVehiclesQueryHandler>> _loggerMock;
    private readonly SearchVehiclesQueryHandler _handler;
    private readonly Guid _pickupLocationId = Guid.NewGuid();
    private readonly Guid _returnLocationId = Guid.NewGuid();
    private readonly Guid _marketId = Guid.NewGuid();
    private readonly Guid _vehicleTypeId = Guid.NewGuid();

    public SearchVehiclesQueryHandlerTests()
    {
        _vehicleRepositoryMock = new Mock<IVehicleRepository>();
        _reservationRepositoryMock = new Mock<IReservationRepository>();
        _locationRepositoryMock = new Mock<ILocationRepository>();
        _vehicleTypeRepositoryMock = new Mock<IVehicleTypeRepository>();
        _loggerMock = new Mock<ILogger<SearchVehiclesQueryHandler>>();

        _handler = new SearchVehiclesQueryHandler(
            _vehicleRepositoryMock.Object,
            _reservationRepositoryMock.Object,
            _locationRepositoryMock.Object,
            _vehicleTypeRepositoryMock.Object,
            _loggerMock.Object);
    }

    [Fact]
    public async Task Handle_WithValidQuery_ShouldReturnAvailableVehicles()
    {
        // Arrange
        DateTime pickupDate = DateTime.UtcNow.AddDays(1);
        DateTime returnDate = DateTime.UtcNow.AddDays(3);
        SearchVehiclesQuery query = new(_pickupLocationId, _returnLocationId, pickupDate, returnDate);

        Location pickupLocation = Location.Create("Airport", "123 Main St", _marketId, new Coordinates(40.7128m, -74.0060m));
        Vehicle vehicle = Vehicle.Create("ABC123", _vehicleTypeId, _pickupLocationId, [_marketId]);
        VehicleType vehicleType = VehicleType.Create("Sedan", "Economy", 5, 4, TransmissionType.Automatic, 50m);

        _locationRepositoryMock.Setup(x => x.GetByIdAsync(_pickupLocationId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(pickupLocation);
        _vehicleRepositoryMock.Setup(x => x.GetAvailableVehiclesAsync(_pickupLocationId, _marketId, It.IsAny<CancellationToken>()))
            .ReturnsAsync([vehicle]);
        _reservationRepositoryMock.Setup(x => x.GetConflictingReservationsAsync(It.IsAny<List<Guid>>(), It.IsAny<DateRange>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);
        _vehicleTypeRepositoryMock.Setup(x => x.GetByIdAsync(_vehicleTypeId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(vehicleType);

        // Act
        List<VehicleDto> result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeEmpty();
        result.Should().HaveCount(1);
        result[0].LicensePlate.Should().Be("ABC123");
        result[0].VehicleTypeName.Should().Be("Sedan");
    }

    [Fact]
    public async Task Handle_WithNonExistentPickupLocation_ShouldThrowKeyNotFoundException()
    {
        // Arrange
        DateTime pickupDate = DateTime.UtcNow.AddDays(1);
        DateTime returnDate = DateTime.UtcNow.AddDays(3);
        SearchVehiclesQuery query = new(_pickupLocationId, _returnLocationId, pickupDate, returnDate);

        _locationRepositoryMock.Setup(x => x.GetByIdAsync(_pickupLocationId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Location?)null);

        // Act
        Func<Task> act = async () => await _handler.Handle(query, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<KeyNotFoundException>()
            .WithMessage($"Pickup location {_pickupLocationId} not found");
    }

    [Fact]
    public async Task Handle_WithNoAvailableVehicles_ShouldReturnEmptyList()
    {
        // Arrange
        DateTime pickupDate = DateTime.UtcNow.AddDays(1);
        DateTime returnDate = DateTime.UtcNow.AddDays(3);
        SearchVehiclesQuery query = new(_pickupLocationId, _returnLocationId, pickupDate, returnDate);

        Location pickupLocation = Location.Create("Airport", "123 Main St", _marketId, new Coordinates(40.7128m, -74.0060m));

        _locationRepositoryMock.Setup(x => x.GetByIdAsync(_pickupLocationId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(pickupLocation);
        _vehicleRepositoryMock.Setup(x => x.GetAvailableVehiclesAsync(_pickupLocationId, _marketId, It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);

        // Act
        List<VehicleDto> result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().BeEmpty();
    }

    [Fact]
    public async Task Handle_WithAllVehiclesReserved_ShouldReturnEmptyList()
    {
        // Arrange
        DateTime pickupDate = DateTime.UtcNow.AddDays(1);
        DateTime returnDate = DateTime.UtcNow.AddDays(3);
        SearchVehiclesQuery query = new(_pickupLocationId, _returnLocationId, pickupDate, returnDate);

        Location pickupLocation = Location.Create("Airport", "123 Main St", _marketId, new Coordinates(40.7128m, -74.0060m));
        Vehicle vehicle = Vehicle.Create("ABC123", _vehicleTypeId, _pickupLocationId, [_marketId]);
        vehicle.ChangeStatus(VehicleStatus.Reserved);

        _locationRepositoryMock.Setup(x => x.GetByIdAsync(_pickupLocationId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(pickupLocation);
        _vehicleRepositoryMock.Setup(x => x.GetAvailableVehiclesAsync(_pickupLocationId, _marketId, It.IsAny<CancellationToken>()))
            .ReturnsAsync([vehicle]);

        // Act
        List<VehicleDto> result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().BeEmpty();
    }

    [Fact]
    public async Task Handle_WithConflictingReservations_ShouldExcludeConflictingVehicles()
    {
        // Arrange
        DateTime pickupDate = DateTime.UtcNow.AddDays(1);
        DateTime returnDate = DateTime.UtcNow.AddDays(3);
        SearchVehiclesQuery query = new(_pickupLocationId, _returnLocationId, pickupDate, returnDate);

        Location pickupLocation = Location.Create("Airport", "123 Main St", _marketId, new Coordinates(40.7128m, -74.0060m));
        Vehicle vehicle1 = Vehicle.Create("ABC123", _vehicleTypeId, _pickupLocationId, [_marketId]);
        Vehicle vehicle2 = Vehicle.Create("DEF456", _vehicleTypeId, _pickupLocationId, [_marketId]);
        VehicleType vehicleType = VehicleType.Create("Sedan", "Economy", 5, 4, TransmissionType.Automatic, 50m);

        DateRange conflictingRange = new(pickupDate, returnDate);
        Reservation conflictingReservation = Reservation.Create(
            vehicle1.Id,
            _pickupLocationId,
            _returnLocationId,
            conflictingRange,
            "Test",
            "test@test.com",
            100m);

        _locationRepositoryMock.Setup(x => x.GetByIdAsync(_pickupLocationId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(pickupLocation);
        _vehicleRepositoryMock.Setup(x => x.GetAvailableVehiclesAsync(_pickupLocationId, _marketId, It.IsAny<CancellationToken>()))
            .ReturnsAsync([vehicle1, vehicle2]);
        _reservationRepositoryMock.Setup(x => x.GetConflictingReservationsAsync(It.IsAny<List<Guid>>(), It.IsAny<DateRange>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([conflictingReservation]);
        _vehicleTypeRepositoryMock.Setup(x => x.GetByIdAsync(_vehicleTypeId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(vehicleType);

        // Act
        List<VehicleDto> result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().HaveCount(1);
        result[0].LicensePlate.Should().Be("DEF456");
    }

    [Fact]
    public async Task Handle_WithMissingVehicleType_ShouldReturnUnknownValues()
    {
        // Arrange
        DateTime pickupDate = DateTime.UtcNow.AddDays(1);
        DateTime returnDate = DateTime.UtcNow.AddDays(3);
        SearchVehiclesQuery query = new(_pickupLocationId, _returnLocationId, pickupDate, returnDate);

        Location pickupLocation = Location.Create("Airport", "123 Main St", _marketId, new Coordinates(40.7128m, -74.0060m));
        Vehicle vehicle = Vehicle.Create("ABC123", _vehicleTypeId, _pickupLocationId, [_marketId]);

        _locationRepositoryMock.Setup(x => x.GetByIdAsync(_pickupLocationId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(pickupLocation);
        _vehicleRepositoryMock.Setup(x => x.GetAvailableVehiclesAsync(_pickupLocationId, _marketId, It.IsAny<CancellationToken>()))
            .ReturnsAsync([vehicle]);
        _reservationRepositoryMock.Setup(x => x.GetConflictingReservationsAsync(It.IsAny<List<Guid>>(), It.IsAny<DateRange>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);
        _vehicleTypeRepositoryMock.Setup(x => x.GetByIdAsync(_vehicleTypeId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((VehicleType?)null);

        // Act
        List<VehicleDto> result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().HaveCount(1);
        result[0].VehicleTypeName.Should().Be("Unknown");
        result[0].Category.Should().Be("Unknown");
    }
}
