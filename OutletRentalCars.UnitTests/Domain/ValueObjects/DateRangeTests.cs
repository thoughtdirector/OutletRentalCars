using FluentAssertions;
using OutletRentalCars.Domain.ValueObjects;

namespace OutletRentalCars.UnitTests.Domain.ValueObjects;

public class DateRangeTests
{
    [Fact]
    public void Create_WithValidDates_ShouldCreateDateRange()
    {
        // Arrange
        DateTime startDate = DateTime.UtcNow.AddDays(1);
        DateTime endDate = DateTime.UtcNow.AddDays(3);

        // Act
        DateRange dateRange = new(startDate, endDate);

        // Assert
        dateRange.StartDate.Should().Be(startDate);
        dateRange.EndDate.Should().Be(endDate);
    }

    [Fact]
    public void Create_WithEndDateBeforeStartDate_ShouldThrowArgumentException()
    {
        // Arrange
        DateTime startDate = DateTime.UtcNow.AddDays(3);
        DateTime endDate = DateTime.UtcNow.AddDays(1);

        // Act
        Action act = () => new DateRange(startDate, endDate);

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("End date must be after start date*");
    }

    [Fact]
    public void Create_WithEndDateEqualToStartDate_ShouldThrowArgumentException()
    {
        // Arrange
        DateTime startDate = DateTime.UtcNow.AddDays(1);

        // Act
        Action act = () => new DateRange(startDate, startDate);

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("End date must be after start date*");
    }

    [Fact]
    public void Create_WithStartDateInPast_ShouldThrowArgumentException()
    {
        // Arrange
        DateTime startDate = DateTime.UtcNow.AddDays(-2);
        DateTime endDate = DateTime.UtcNow.AddDays(1);

        // Act
        Action act = () => new DateRange(startDate, endDate);

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("Start date cannot be in the past*");
    }

    [Fact]
    public void OverlapsWith_WithOverlappingRanges_ShouldReturnTrue()
    {
        // Arrange
        DateRange range1 = new(DateTime.UtcNow.AddDays(1), DateTime.UtcNow.AddDays(3));
        DateRange range2 = new(DateTime.UtcNow.AddDays(2), DateTime.UtcNow.AddDays(4));

        // Act
        bool result = range1.OverlapsWith(range2);

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public void OverlapsWith_WithNonOverlappingRanges_ShouldReturnFalse()
    {
        // Arrange
        DateRange range1 = new(DateTime.UtcNow.AddDays(1), DateTime.UtcNow.AddDays(3));
        DateRange range2 = new(DateTime.UtcNow.AddDays(5), DateTime.UtcNow.AddDays(7));

        // Act
        bool result = range1.OverlapsWith(range2);

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public void OverlapsWith_WithAdjacentRanges_ShouldReturnFalse()
    {
        // Arrange
        DateRange range1 = new(DateTime.UtcNow.AddDays(1), DateTime.UtcNow.AddDays(3));
        DateRange range2 = new(DateTime.UtcNow.AddDays(3), DateTime.UtcNow.AddDays(5));

        // Act
        bool result = range1.OverlapsWith(range2);

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public void DurationInDays_WithTwoDayRange_ShouldReturnCorrectDays()
    {
        // Arrange
        DateTime start = DateTime.UtcNow.AddDays(1);
        DateTime end = start.AddDays(2);

        // Act
        DateRange dateRange = new(start, end);

        // Assert
        dateRange.DurationInDays.Should().BeGreaterThanOrEqualTo(2);
    }

    [Fact]
    public void DurationInDays_WithPartialDay_ShouldRoundUp()
    {
        // Arrange
        DateTime startDate = DateTime.UtcNow.AddDays(1).AddHours(10);
        DateTime endDate = startDate.AddHours(25);

        // Act
        DateRange dateRange = new(startDate, endDate);

        // Assert
        dateRange.DurationInDays.Should().BeGreaterThan(1);
    }

    [Fact]
    public void ToString_ShouldReturnFormattedString()
    {
        // Arrange
        DateTime startDate = DateTime.UtcNow.AddDays(1);
        DateTime endDate = startDate.AddDays(2);
        DateRange dateRange = new(startDate, endDate);

        // Act
        string result = dateRange.ToString();

        // Assert
        result.Should().NotBeNullOrEmpty();
        result.Should().Contain(startDate.ToString("yyyy-MM-dd"));
        result.Should().Contain(endDate.ToString("yyyy-MM-dd"));
    }
}
