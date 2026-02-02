using FluentAssertions;
using Moq;
using OutletRentalCars.Application.Commands.CreateReservation;
using OutletRentalCars.Application.DTOs;
using OutletRentalCars.Domain.Entities;
using OutletRentalCars.Domain.Enums;
using OutletRentalCars.Domain.Interfaces;
using OutletRentalCars.Domain.ValueObjects;
namespace OutletRentalCars.UnitTests.Application.Commands;
public class CreateReservationCommandHandlerTests
{
    private readonly Mock<IVehicleRepository> _vehicleRepositoryMock;
    private readonly Mock<IReservationRepository> _reservationRepositoryMock;
    private readonly Mock<ILocationRepository> _locationRepositoryMock;
    private readonly Mock<IVehicleTypeRepository> _vehicleTypeRepositoryMock;
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly Mock<Microsoft.Extensions.Logging.ILogger<CreateReservationCommandHandler>> _loggerMock;
    private readonly CreateReservationCommandHandler _handler;
    private readonly Guid _vehicleId = Guid.NewGuid();
    private readonly Guid _pickupLocationId = Guid.NewGuid();
    private readonly Guid _returnLocationId = Guid.NewGuid();
    private readonly Guid _vehicleTypeId = Guid.NewGuid();
    private readonly Guid _marketId = Guid.NewGuid();
    public CreateReservationCommandHandlerTests()
    {
        _vehicleRepositoryMock = new Mock<IVehicleRepository>();
        _reservationRepositoryMock = new Mock<IReservationRepository>();
        _locationRepositoryMock = new Mock<ILocationRepository>();
        _vehicleTypeRepositoryMock = new Mock<IVehicleTypeRepository>();
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _loggerMock = new Mock<Microsoft.Extensions.Logging.ILogger<CreateReservationCommandHandler>>();
        _handler = new CreateReservationCommandHandler(
            _vehicleRepositoryMock.Object,
            _reservationRepositoryMock.Object,
            _locationRepositoryMock.Object,
            _vehicleTypeRepositoryMock.Object,
            _unitOfWorkMock.Object,
            _loggerMock.Object);
    }
    [Fact]
    public async Task Handle_WithValidData_ShouldCreateReservation()
    {
        DateTime pickupDate = DateTime.UtcNow.AddDays(1);
        DateTime returnDate = DateTime.UtcNow.AddDays(3);
        CreateReservationCommand command = new(
            _vehicleId,
            _pickupLocationId,
            _returnLocationId,
            pickupDate,
            returnDate,
            "John Doe",
            "john@example.com");
        Vehicle vehicle = Vehicle.Create("ABC123", _vehicleTypeId, _pickupLocationId, [_marketId]);
        Location pickupLocation = Location.Create("Airport", "123 Main St", _marketId, new Coordinates(40.7128m, -74.0060m));
        Location returnLocation = Location.Create("Downtown", "456 Oak Ave", _marketId, new Coordinates(40.7589m, -73.9851m));
        VehicleType vehicleType = VehicleType.Create("Sedan", "Economy", 5, 4, TransmissionType.Automatic, 50m);
        _vehicleRepositoryMock.Setup(x => x.GetByIdAsync(_vehicleId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(vehicle);
        _locationRepositoryMock.Setup(x => x.GetByIdAsync(_pickupLocationId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(pickupLocation);
        _locationRepositoryMock.Setup(x => x.GetByIdAsync(_returnLocationId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(returnLocation);
        _reservationRepositoryMock.Setup(x => x.GetActiveReservationsByVehicleIdAsync(_vehicleId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Reservation>());
        _vehicleTypeRepositoryMock.Setup(x => x.GetByIdAsync(_vehicleTypeId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(vehicleType);
        _unitOfWorkMock.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);
        ReservationDto result = await _handler.Handle(command, CancellationToken.None);
        result.Should().NotBeNull();
        result.VehicleId.Should().Be(_vehicleId);
        result.CustomerName.Should().Be("John Doe");
        result.CustomerEmail.Should().Be("john@example.com");
        result.TotalPrice.Should().BeGreaterThan(0);
        _reservationRepositoryMock.Verify(x => x.AddAsync(It.IsAny<Reservation>(), It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWorkMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
    [Fact]
    public async Task Handle_WithVehicleNotFound_ShouldThrowKeyNotFoundException()
    {
        DateTime pickupDate = DateTime.UtcNow.AddDays(1);
        DateTime returnDate = DateTime.UtcNow.AddDays(3);
        CreateReservationCommand command = new(
            _vehicleId,
            _pickupLocationId,
            _returnLocationId,
            pickupDate,
            returnDate,
            "John Doe",
            "john@example.com");
        _vehicleRepositoryMock.Setup(x => x.GetByIdAsync(_vehicleId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Vehicle?)null);
        Func<Task> act = async () => await _handler.Handle(command, CancellationToken.None);
        await act.Should().ThrowAsync<KeyNotFoundException>()
            .WithMessage($"Vehicle {_vehicleId} not found");
    }
    [Fact]
    public async Task Handle_WithVehicleNotEnabledForMarket_ShouldThrowInvalidOperationException()
    {
        DateTime pickupDate = DateTime.UtcNow.AddDays(1);
        DateTime returnDate = DateTime.UtcNow.AddDays(3);
        CreateReservationCommand command = new(
            _vehicleId,
            _pickupLocationId,
            _returnLocationId,
            pickupDate,
            returnDate,
            "John Doe",
            "john@example.com");
        Guid differentMarketId = Guid.NewGuid();
        Vehicle vehicle = Vehicle.Create("ABC123", _vehicleTypeId, _pickupLocationId, [differentMarketId]);
        Location pickupLocation = Location.Create("Airport", "123 Main St", _marketId, new Coordinates(40.7128m, -74.0060m));
        Location returnLocation = Location.Create("Downtown", "456 Oak Ave", _marketId, new Coordinates(40.7589m, -73.9851m));
        _vehicleRepositoryMock.Setup(x => x.GetByIdAsync(_vehicleId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(vehicle);
        _locationRepositoryMock.Setup(x => x.GetByIdAsync(_pickupLocationId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(pickupLocation);
        _locationRepositoryMock.Setup(x => x.GetByIdAsync(_returnLocationId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(returnLocation);
        _reservationRepositoryMock.Setup(x => x.GetActiveReservationsByVehicleIdAsync(_vehicleId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Reservation>());
        Func<Task> act = async () => await _handler.Handle(command, CancellationToken.None);
        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage($"Vehicle is not enabled for market {_marketId}");
    }
    [Fact]
    public async Task Handle_WithVehicleNotAvailable_ShouldThrowInvalidOperationException()
    {
        DateTime pickupDate = DateTime.UtcNow.AddDays(1);
        DateTime returnDate = DateTime.UtcNow.AddDays(3);
        CreateReservationCommand command = new(
            _vehicleId,
            _pickupLocationId,
            _returnLocationId,
            pickupDate,
            returnDate,
            "John Doe",
            "john@example.com");
        Vehicle vehicle = Vehicle.Create("ABC123", _vehicleTypeId, _pickupLocationId, [_marketId]);
        Location pickupLocation = Location.Create("Airport", "123 Main St", _marketId, new Coordinates(40.7128m, -74.0060m));
        Location returnLocation = Location.Create("Downtown", "456 Oak Ave", _marketId, new Coordinates(40.7589m, -73.9851m));
        VehicleType vehicleType = VehicleType.Create("Sedan", "Economy", 5, 4, TransmissionType.Automatic, 50m);
        DateRange conflictingRange = new(DateTime.UtcNow.AddDays(1), DateTime.UtcNow.AddDays(3));
        Reservation conflictingReservation = Reservation.Create(
            _vehicleId,
            _pickupLocationId,
            _returnLocationId,
            conflictingRange,
            "Other Customer",
            "other@example.com",
            100m);
        _vehicleRepositoryMock.Setup(x => x.GetByIdAsync(_vehicleId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(vehicle);
        _locationRepositoryMock.Setup(x => x.GetByIdAsync(_pickupLocationId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(pickupLocation);
        _locationRepositoryMock.Setup(x => x.GetByIdAsync(_returnLocationId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(returnLocation);
        _vehicleTypeRepositoryMock.Setup(x => x.GetByIdAsync(_vehicleTypeId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(vehicleType);
        _reservationRepositoryMock.Setup(x => x.GetActiveReservationsByVehicleIdAsync(_vehicleId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Reservation> { conflictingReservation });
        Func<Task> act = async () => await _handler.Handle(command, CancellationToken.None);
        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("Vehicle is not available for the requested dates");
    }
}
