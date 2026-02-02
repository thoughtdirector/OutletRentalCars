using FluentAssertions;
using OutletRentalCars.Domain.Entities;
using OutletRentalCars.Domain.ValueObjects;
namespace OutletRentalCars.UnitTests.Domain.Entities;
public class LocationTests
{
    private readonly Guid _marketId = Guid.NewGuid();
    [Fact]
    public void Create_WithValidData_ShouldCreateLocation()
    {
        Coordinates coordinates = new(40.7128m, -74.0060m);
        Location location = Location.Create("Airport", "123 Main St", _marketId, coordinates);
        location.Should().NotBeNull();
        location.Name.Should().Be("Airport");
        location.Address.Should().Be("123 Main St");
        location.MarketId.Should().Be(_marketId);
        location.IsActive.Should().BeTrue();
    }
    [Fact]
    public void Create_WithEmptyName_ShouldThrowArgumentException()
    {
        Coordinates coordinates = new(40.7128m, -74.0060m);
        Action act = () => Location.Create("", "123 Main St", _marketId, coordinates);
        act.Should().Throw<ArgumentException>()
            .WithMessage("Location name cannot be empty*");
    }
    [Fact]
    public void Create_WithEmptyAddress_ShouldThrowArgumentException()
    {
        Coordinates coordinates = new(40.7128m, -74.0060m);
        Action act = () => Location.Create("Airport", "", _marketId, coordinates);
        act.Should().Throw<ArgumentException>()
            .WithMessage("Address cannot be empty*");
    }
    [Fact]
    public void Create_WithEmptyMarketId_ShouldThrowArgumentException()
    {
        Coordinates coordinates = new(40.7128m, -74.0060m);
        Action act = () => Location.Create("Airport", "123 Main St", Guid.Empty, coordinates);
        act.Should().Throw<ArgumentException>()
            .WithMessage("Market ID cannot be empty*");
    }
    [Fact]
    public void UpdateCoordinates_WithValidCoordinates_ShouldUpdate()
    {
        Coordinates coordinates1 = new(40.7128m, -74.0060m);
        Coordinates coordinates2 = new(40.7589m, -73.9851m);
        Location location = Location.Create("Airport", "123 Main St", _marketId, coordinates1);
        location.UpdateCoordinates(coordinates2);
        location.Coordinates.Latitude.Should().Be(40.7589m);
        location.Coordinates.Longitude.Should().Be(-73.9851m);
    }
    [Fact]
    public void Activate_ShouldSetIsActiveToTrue()
    {
        Coordinates coordinates = new(40.7128m, -74.0060m);
        Location location = Location.Create("Airport", "123 Main St", _marketId, coordinates);
        location.Deactivate();
        location.Activate();
        location.IsActive.Should().BeTrue();
    }
    [Fact]
    public void Deactivate_ShouldSetIsActiveToFalse()
    {
        Coordinates coordinates = new(40.7128m, -74.0060m);
        Location location = Location.Create("Airport", "123 Main St", _marketId, coordinates);
        location.Deactivate();
        location.IsActive.Should().BeFalse();
    }
}
