namespace OutletRentalCars.Domain.ValueObjects;
public record Coordinates
{
    public decimal Latitude { get; init; }
    public decimal Longitude { get; init; }
    public Coordinates(decimal latitude, decimal longitude)
    {
        if (latitude < -90 || latitude > 90)
            throw new ArgumentException("Latitude must be between -90 and 90 degrees", nameof(latitude));
        if (longitude < -180 || longitude > 180)
            throw new ArgumentException("Longitude must be between -180 and 180 degrees", nameof(longitude));
        Latitude = latitude;
        Longitude = longitude;
    }
    public override string ToString() => $"({Latitude}, {Longitude})";
}