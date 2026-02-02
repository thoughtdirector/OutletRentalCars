using FluentAssertions;
using OutletRentalCars.Domain.ValueObjects;

namespace OutletRentalCars.UnitTests.Domain.ValueObjects;

public class CoordinatesTests
{
    [Fact]
    public void Create_WithValidCoordinates_ShouldCreateCoordinates()
    {
        // Arrange & Act
        Coordinates coordinates = new(40.7128m, -74.0060m);

        // Assert
        coordinates.Latitude.Should().Be(40.7128m);
        coordinates.Longitude.Should().Be(-74.0060m);
    }

    [Fact]
    public void Create_WithInvalidLatitude_ShouldThrowArgumentException()
    {
        // Arrange & Act
        Action act = () => new Coordinates(91m, -74.0060m);

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("Latitude must be between -90 and 90 degrees*");
    }

    [Fact]
    public void Create_WithInvalidLongitude_ShouldThrowArgumentException()
    {
        // Arrange & Act
        Action act = () => new Coordinates(40.7128m, -181m);

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("Longitude must be between -180 and 180 degrees*");
    }

    [Fact]
    public void ToString_ShouldReturnFormattedString()
    {
        // Arrange
        Coordinates coordinates = new(40.7128m, -74.0060m);

        // Act
        string result = coordinates.ToString();

        // Assert
        result.Should().NotBeNullOrEmpty();
        result.Should().Contain(coordinates.Latitude.ToString());
        result.Should().Contain(coordinates.Longitude.ToString());
    }
}
