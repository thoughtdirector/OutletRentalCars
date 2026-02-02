using FluentAssertions;
using OutletRentalCars.Domain.Entities;
namespace OutletRentalCars.UnitTests.Domain.Entities;
public class MarketTests
{
    [Fact]
    public void Create_WithValidData_ShouldCreateMarket()
    {
        Market market = Market.Create("US", "United States", "USD");
        market.Should().NotBeNull();
        market.CountryCode.Should().Be("US");
        market.CountryName.Should().Be("United States");
        market.Currency.Should().Be("USD");
        market.IsActive.Should().BeTrue();
    }
    [Fact]
    public void Create_WithEmptyCountryCode_ShouldThrowArgumentException()
    {
        Action act = () => Market.Create("", "United States", "USD");
        act.Should().Throw<ArgumentException>()
            .WithMessage("Country code cannot be empty*");
    }
    [Fact]
    public void Activate_ShouldSetIsActiveToTrue()
    {
        Market market = Market.Create("US", "United States", "USD");
        market.Deactivate();
        market.Activate();
        market.IsActive.Should().BeTrue();
    }
    [Fact]
    public void Deactivate_ShouldSetIsActiveToFalse()
    {
        Market market = Market.Create("US", "United States", "USD");
        market.Deactivate();
        market.IsActive.Should().BeFalse();
    }
}
