namespace OutletRentalCars.Application.DTOs;
public class ReservationDto
{
    public Guid Id { get; set; }
    public Guid VehicleId { get; set; }
    public string VehicleLicensePlate { get; set; } = string.Empty;
    public Guid PickupLocationId { get; set; }
    public string PickupLocationName { get; set; } = string.Empty;
    public Guid ReturnLocationId { get; set; }
    public string ReturnLocationName { get; set; } = string.Empty;
    public DateTime PickupDate { get; set; }
    public DateTime ReturnDate { get; set; }
    public string Status { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerEmail { get; set; } = string.Empty;
    public decimal TotalPrice { get; set; }
    public DateTime CreatedAt { get; set; }
}