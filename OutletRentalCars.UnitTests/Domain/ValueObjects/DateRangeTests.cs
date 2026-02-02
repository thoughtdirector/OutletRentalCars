using FluentAssertions;
using OutletRentalCars.Domain.ValueObjects;
namespace OutletRentalCars.UnitTests.Domain.ValueObjects;
public class DateRangeTests
{
    [Fact]
    public void Create_WithValidDates_ShouldCreateDateRange()
    {
        DateTime startDate = DateTime.UtcNow.AddDays(1);
        DateTime endDate = DateTime.UtcNow.AddDays(3);
        DateRange dateRange = new(startDate, endDate);
        dateRange.StartDate.Should().Be(startDate);
        dateRange.EndDate.Should().Be(endDate);
    }
    [Fact]
    public void Create_WithEndDateBeforeStartDate_ShouldThrowArgumentException()
    {
        DateTime startDate = DateTime.UtcNow.AddDays(3);
        DateTime endDate = DateTime.UtcNow.AddDays(1);
        Action act = () => new DateRange(startDate, endDate);
        act.Should().Throw<ArgumentException>()
            .WithMessage("End date must be after start date*");
    }
    [Fact]
    public void Create_WithEndDateEqualToStartDate_ShouldThrowArgumentException()
    {
        DateTime startDate = DateTime.UtcNow.AddDays(1);
        Action act = () => new DateRange(startDate, startDate);
        act.Should().Throw<ArgumentException>()
            .WithMessage("End date must be after start date*");
    }
    [Fact]
    public void Create_WithStartDateInPast_ShouldThrowArgumentException()
    {
        DateTime startDate = DateTime.UtcNow.AddDays(-2);
        DateTime endDate = DateTime.UtcNow.AddDays(1);
        Action act = () => new DateRange(startDate, endDate);
        act.Should().Throw<ArgumentException>()
            .WithMessage("Start date cannot be in the past*");
    }
    [Fact]
    public void OverlapsWith_WithOverlappingRanges_ShouldReturnTrue()
    {
        DateRange range1 = new(DateTime.UtcNow.AddDays(1), DateTime.UtcNow.AddDays(3));
        DateRange range2 = new(DateTime.UtcNow.AddDays(2), DateTime.UtcNow.AddDays(4));
        bool result = range1.OverlapsWith(range2);
        result.Should().BeTrue();
    }
    [Fact]
    public void OverlapsWith_WithNonOverlappingRanges_ShouldReturnFalse()
    {
        DateRange range1 = new(DateTime.UtcNow.AddDays(1), DateTime.UtcNow.AddDays(3));
        DateRange range2 = new(DateTime.UtcNow.AddDays(5), DateTime.UtcNow.AddDays(7));
        bool result = range1.OverlapsWith(range2);
        result.Should().BeFalse();
    }
    [Fact]
    public void OverlapsWith_WithAdjacentRanges_ShouldReturnFalse()
    {
        DateRange range1 = new(DateTime.UtcNow.AddDays(1), DateTime.UtcNow.AddDays(3));
        DateRange range2 = new(DateTime.UtcNow.AddDays(3), DateTime.UtcNow.AddDays(5));
        bool result = range1.OverlapsWith(range2);
        result.Should().BeFalse();
    }
    [Fact]
    public void DurationInDays_WithTwoDayRange_ShouldReturnCorrectDays()
    {
        DateTime start = DateTime.UtcNow.AddDays(1);
        DateTime end = start.AddDays(2);
        DateRange dateRange = new(start, end);
        dateRange.DurationInDays.Should().BeGreaterThanOrEqualTo(2);
    }
    [Fact]
    public void DurationInDays_WithPartialDay_ShouldRoundUp()
    {
        DateTime startDate = DateTime.UtcNow.AddDays(1).AddHours(10);
        DateTime endDate = startDate.AddHours(25);
        DateRange dateRange = new(startDate, endDate);
        dateRange.DurationInDays.Should().BeGreaterThan(1);
    }
    [Fact]
    public void ToString_ShouldReturnFormattedString()
    {
        DateTime startDate = DateTime.UtcNow.AddDays(1);
        DateTime endDate = startDate.AddDays(2);
        DateRange dateRange = new(startDate, endDate);
        string result = dateRange.ToString();
        result.Should().NotBeNullOrEmpty();
        result.Should().Contain(startDate.ToString("yyyy-MM-dd"));
        result.Should().Contain(endDate.ToString("yyyy-MM-dd"));
    }
}
