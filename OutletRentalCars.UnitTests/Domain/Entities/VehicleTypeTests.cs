using FluentAssertions;
using OutletRentalCars.Domain.Entities;
using OutletRentalCars.Domain.Enums;
namespace OutletRentalCars.UnitTests.Domain.Entities;
public class VehicleTypeTests
{
    [Fact]
    public void Create_WithValidData_ShouldCreateVehicleType()
    {
        VehicleType vehicleType = VehicleType.Create("Sedan", "Economy", 5, 4, TransmissionType.Automatic, 50m);
        vehicleType.Should().NotBeNull();
        vehicleType.Name.Should().Be("Sedan");
        vehicleType.Category.Should().Be("Economy");
        vehicleType.PassengerCapacity.Should().Be(5);
        vehicleType.DoorsCount.Should().Be(4);
        vehicleType.Transmission.Should().Be(TransmissionType.Automatic);
        vehicleType.BasePricePerDay.Should().Be(50m);
    }
    [Fact]
    public void Create_WithEmptyName_ShouldThrowArgumentException()
    {
        Action act = () => VehicleType.Create("", "Economy", 5, 4, TransmissionType.Automatic, 50m);
        act.Should().Throw<ArgumentException>()
            .WithMessage("Vehicle type name cannot be empty*");
    }
    [Fact]
    public void Create_WithZeroPassengerCapacity_ShouldThrowArgumentException()
    {
        Action act = () => VehicleType.Create("Sedan", "Economy", 0, 4, TransmissionType.Automatic, 50m);
        act.Should().Throw<ArgumentException>()
            .WithMessage("Passenger capacity must be positive*");
    }
    [Fact]
    public void UpdatePrice_WithValidPrice_ShouldUpdate()
    {
        VehicleType vehicleType = VehicleType.Create("Sedan", "Economy", 5, 4, TransmissionType.Automatic, 50m);
        vehicleType.UpdatePrice(60m);
        vehicleType.BasePricePerDay.Should().Be(60m);
    }
    [Fact]
    public void UpdatePrice_WithZeroPrice_ShouldThrowArgumentException()
    {
        VehicleType vehicleType = VehicleType.Create("Sedan", "Economy", 5, 4, TransmissionType.Automatic, 50m);
        Action act = () => vehicleType.UpdatePrice(0m);
        act.Should().Throw<ArgumentException>()
            .WithMessage("Price must be positive*");
    }
}
