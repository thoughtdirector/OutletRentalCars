namespace OutletRentalCars.Domain.ValueObjects;
public record DateRange
{
    public DateTime StartDate { get; init; }
    public DateTime EndDate { get; init; }
    public DateRange(DateTime startDate, DateTime endDate)
    {
        if (endDate <= startDate)
            throw new ArgumentException("End date must be after start date", nameof(endDate));
        if (startDate < DateTime.UtcNow.AddHours(-1))
            throw new ArgumentException("Start date cannot be in the past", nameof(startDate));
        StartDate = startDate;
        EndDate = endDate;
    }
    public bool OverlapsWith(DateRange other)
    {
        return StartDate < other.EndDate && other.StartDate < EndDate;
    }
    public int DurationInDays => (int)Math.Ceiling((EndDate - StartDate).TotalDays);
    public override string ToString() => $"{StartDate:yyyy-MM-dd HH:mm} - {EndDate:yyyy-MM-dd HH:mm}";
}