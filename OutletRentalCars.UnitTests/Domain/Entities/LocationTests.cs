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
        // Arrange
        Coordinates coordinates = new(40.7128m, -74.0060m);

        // Act
        Location location = Location.Create("Airport", "123 Main St", _marketId, coordinates);

        // Assert
        location.Should().NotBeNull();
        location.Name.Should().Be("Airport");
        location.Address.Should().Be("123 Main St");
        location.MarketId.Should().Be(_marketId);
        location.IsActive.Should().BeTrue();
    }

    [Fact]
    public void Create_WithEmptyName_ShouldThrowArgumentException()
    {
        // Arrange
        Coordinates coordinates = new(40.7128m, -74.0060m);

        // Act
        Action act = () => Location.Create("", "123 Main St", _marketId, coordinates);

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("Location name cannot be empty*");
    }

    [Fact]
    public void Create_WithEmptyAddress_ShouldThrowArgumentException()
    {
        // Arrange
        Coordinates coordinates = new(40.7128m, -74.0060m);

        // Act
        Action act = () => Location.Create("Airport", "", _marketId, coordinates);

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("Address cannot be empty*");
    }

    [Fact]
    public void Create_WithEmptyMarketId_ShouldThrowArgumentException()
    {
        // Arrange
        Coordinates coordinates = new(40.7128m, -74.0060m);

        // Act
        Action act = () => Location.Create("Airport", "123 Main St", Guid.Empty, coordinates);

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("Market ID cannot be empty*");
    }

    [Fact]
    public void UpdateCoordinates_WithValidCoordinates_ShouldUpdate()
    {
        // Arrange
        Coordinates coordinates1 = new(40.7128m, -74.0060m);
        Coordinates coordinates2 = new(40.7589m, -73.9851m);
        Location location = Location.Create("Airport", "123 Main St", _marketId, coordinates1);

        // Act
        location.UpdateCoordinates(coordinates2);

        // Assert
        location.Coordinates.Latitude.Should().Be(40.7589m);
        location.Coordinates.Longitude.Should().Be(-73.9851m);
    }

    [Fact]
    public void Activate_ShouldSetIsActiveToTrue()
    {
        // Arrange
        Coordinates coordinates = new(40.7128m, -74.0060m);
        Location location = Location.Create("Airport", "123 Main St", _marketId, coordinates);
        location.Deactivate();

        // Act
        location.Activate();

        // Assert
        location.IsActive.Should().BeTrue();
    }

    [Fact]
    public void Deactivate_ShouldSetIsActiveToFalse()
    {
        // Arrange
        Coordinates coordinates = new(40.7128m, -74.0060m);
        Location location = Location.Create("Airport", "123 Main St", _marketId, coordinates);

        // Act
        location.Deactivate();

        // Assert
        location.IsActive.Should().BeFalse();
    }
}
