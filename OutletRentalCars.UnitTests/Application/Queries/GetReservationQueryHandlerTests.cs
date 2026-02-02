using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using OutletRentalCars.Application.DTOs;
using OutletRentalCars.Application.Queries.GetReservation;
using OutletRentalCars.Domain.Entities;
using OutletRentalCars.Domain.Interfaces;
using OutletRentalCars.Domain.ValueObjects;

namespace OutletRentalCars.UnitTests.Application.Queries;

public class GetReservationQueryHandlerTests
{
    private readonly Mock<IReservationRepository> _reservationRepositoryMock;
    private readonly Mock<IVehicleRepository> _vehicleRepositoryMock;
    private readonly Mock<ILocationRepository> _locationRepositoryMock;
    private readonly Mock<ILogger<GetReservationQueryHandler>> _loggerMock;
    private readonly GetReservationQueryHandler _handler;
    private readonly Guid _reservationId = Guid.NewGuid();
    private readonly Guid _vehicleId = Guid.NewGuid();
    private readonly Guid _vehicleTypeId = Guid.NewGuid();
    private readonly Guid _pickupLocationId = Guid.NewGuid();
    private readonly Guid _returnLocationId = Guid.NewGuid();
    private readonly Guid _marketId = Guid.NewGuid();

    public GetReservationQueryHandlerTests()
    {
        _reservationRepositoryMock = new Mock<IReservationRepository>();
        _vehicleRepositoryMock = new Mock<IVehicleRepository>();
        _locationRepositoryMock = new Mock<ILocationRepository>();
        _loggerMock = new Mock<ILogger<GetReservationQueryHandler>>();

        _handler = new GetReservationQueryHandler(
            _reservationRepositoryMock.Object,
            _vehicleRepositoryMock.Object,
            _locationRepositoryMock.Object,
            _loggerMock.Object);
    }

    [Fact]
    public async Task Handle_WithValidReservation_ShouldReturnReservationDto()
    {
        // Arrange
        GetReservationQuery query = new(_reservationId);
        DateRange dateRange = new(DateTime.UtcNow.AddDays(1), DateTime.UtcNow.AddDays(3));
        Reservation reservation = Reservation.Create(
            _vehicleId,
            _pickupLocationId,
            _returnLocationId,
            dateRange,
            "John Doe",
            "john@example.com",
            150m);

        Vehicle vehicle = Vehicle.Create("ABC123", _vehicleTypeId, _pickupLocationId, [_marketId]);
        Location pickupLocation = Location.Create("Airport", "123 Main St", _marketId, new Coordinates(40.7128m, -74.0060m));
        Location returnLocation = Location.Create("Downtown", "456 Oak Ave", _marketId, new Coordinates(40.7589m, -73.9851m));

        _reservationRepositoryMock.Setup(x => x.GetByIdAsync(_reservationId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(reservation);
        _vehicleRepositoryMock.Setup(x => x.GetByIdAsync(_vehicleId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(vehicle);
        _locationRepositoryMock.Setup(x => x.GetByIdAsync(_pickupLocationId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(pickupLocation);
        _locationRepositoryMock.Setup(x => x.GetByIdAsync(_returnLocationId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(returnLocation);

        // Act
        ReservationDto result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.CustomerName.Should().Be("John Doe");
        result.CustomerEmail.Should().Be("john@example.com");
        result.TotalPrice.Should().Be(150m);
        result.VehicleLicensePlate.Should().Be("ABC123");
        result.PickupLocationName.Should().Be("Airport");
        result.ReturnLocationName.Should().Be("Downtown");
    }

    [Fact]
    public async Task Handle_WithNonExistentReservation_ShouldThrowKeyNotFoundException()
    {
        // Arrange
        GetReservationQuery query = new(_reservationId);

        _reservationRepositoryMock.Setup(x => x.GetByIdAsync(_reservationId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Reservation?)null);

        // Act
        Func<Task> act = async () => await _handler.Handle(query, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<KeyNotFoundException>()
            .WithMessage($"Reservation {_reservationId} not found");
    }

    [Fact]
    public async Task Handle_WithMissingVehicle_ShouldReturnNAForVehiclePlate()
    {
        // Arrange
        GetReservationQuery query = new(_reservationId);
        DateRange dateRange = new(DateTime.UtcNow.AddDays(1), DateTime.UtcNow.AddDays(3));
        Reservation reservation = Reservation.Create(
            _vehicleId,
            _pickupLocationId,
            _returnLocationId,
            dateRange,
            "John Doe",
            "john@example.com",
            150m);

        _reservationRepositoryMock.Setup(x => x.GetByIdAsync(_reservationId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(reservation);
        _vehicleRepositoryMock.Setup(x => x.GetByIdAsync(_vehicleId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Vehicle?)null);
        _locationRepositoryMock.Setup(x => x.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Location?)null);

        // Act
        ReservationDto result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.VehicleLicensePlate.Should().Be("N/A");
        result.PickupLocationName.Should().Be("N/A");
        result.ReturnLocationName.Should().Be("N/A");
    }

    [Fact]
    public async Task Handle_WithMissingLocations_ShouldReturnNAForLocationNames()
    {
        // Arrange
        GetReservationQuery query = new(_reservationId);
        DateRange dateRange = new(DateTime.UtcNow.AddDays(1), DateTime.UtcNow.AddDays(3));
        Reservation reservation = Reservation.Create(
            _vehicleId,
            _pickupLocationId,
            _returnLocationId,
            dateRange,
            "John Doe",
            "john@example.com",
            150m);

        Vehicle vehicle = Vehicle.Create("ABC123", _vehicleTypeId, _pickupLocationId, [_marketId]);

        _reservationRepositoryMock.Setup(x => x.GetByIdAsync(_reservationId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(reservation);
        _vehicleRepositoryMock.Setup(x => x.GetByIdAsync(_vehicleId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(vehicle);
        _locationRepositoryMock.Setup(x => x.GetByIdAsync(_pickupLocationId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Location?)null);
        _locationRepositoryMock.Setup(x => x.GetByIdAsync(_returnLocationId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Location?)null);

        // Act
        ReservationDto result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.VehicleLicensePlate.Should().Be("ABC123");
        result.PickupLocationName.Should().Be("N/A");
        result.ReturnLocationName.Should().Be("N/A");
    }
}
