using FluentAssertions;
using OutletRentalCars.Domain.Entities;

namespace OutletRentalCars.UnitTests.Domain.Entities;

public class MarketTests
{
    [Fact]
    public void Create_WithValidData_ShouldCreateMarket()
    {
        // Arrange & Act
        Market market = Market.Create("US", "United States", "USD");

        // Assert
        market.Should().NotBeNull();
        market.CountryCode.Should().Be("US");
        market.CountryName.Should().Be("United States");
        market.Currency.Should().Be("USD");
        market.IsActive.Should().BeTrue();
    }

    [Fact]
    public void Create_WithEmptyCountryCode_ShouldThrowArgumentException()
    {
        // Arrange & Act
        Action act = () => Market.Create("", "United States", "USD");

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("Country code cannot be empty*");
    }

    [Fact]
    public void Activate_ShouldSetIsActiveToTrue()
    {
        // Arrange
        Market market = Market.Create("US", "United States", "USD");
        market.Deactivate();

        // Act
        market.Activate();

        // Assert
        market.IsActive.Should().BeTrue();
    }

    [Fact]
    public void Deactivate_ShouldSetIsActiveToFalse()
    {
        // Arrange
        Market market = Market.Create("US", "United States", "USD");

        // Act
        market.Deactivate();

        // Assert
        market.IsActive.Should().BeFalse();
    }
}
