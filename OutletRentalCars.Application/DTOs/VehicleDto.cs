namespace OutletRentalCars.Application.DTOs;
public class VehicleDto
{
    public Guid Id { get; set; }
    public string LicensePlate { get; set; } = string.Empty;
    public Guid VehicleTypeId { get; set; }
    public string VehicleTypeName { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public int PassengerCapacity { get; set; }
    public string Transmission { get; set; } = string.Empty;
    public decimal PricePerDay { get; set; }
    public Guid CurrentLocationId { get; set; }
    public string LocationName { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
}