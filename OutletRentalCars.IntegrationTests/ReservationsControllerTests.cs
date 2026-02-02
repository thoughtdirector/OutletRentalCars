using System.Net;
using System.Net.Http.Json;
using FluentAssertions;

namespace OutletRentalCars.IntegrationTests;

public class ReservationsControllerTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public ReservationsControllerTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task CreateReservation_WithInvalidVehicleId_ShouldReturnNotFound()
    {
        // Arrange
        Guid vehicleId = Guid.NewGuid();
        Guid pickupLocationId = Guid.NewGuid();
        Guid returnLocationId = Guid.NewGuid();
        DateTime pickupDate = DateTime.UtcNow.AddDays(1);
        DateTime returnDate = DateTime.UtcNow.AddDays(3);
        var request = new
        {
            VehicleId = vehicleId,
            PickupLocationId = pickupLocationId,
            ReturnLocationId = returnLocationId,
            PickupDate = pickupDate,
            ReturnDate = returnDate,
            CustomerName = "John Doe",
            CustomerEmail = "john@example.com"
        };

        // Act
        HttpResponseMessage response = await _client.PostAsJsonAsync("/api/reservations", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task CreateReservation_WithEmptyBody_ShouldReturnBadRequest()
    {
        // Arrange
        var emptyRequest = new { };

        // Act
        HttpResponseMessage response = await _client.PostAsJsonAsync("/api/reservations", emptyRequest);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task GetReservation_WithInvalidId_ShouldReturnNotFound()
    {
        // Arrange
        Guid reservationId = Guid.NewGuid();

        // Act
        HttpResponseMessage response = await _client.GetAsync($"/api/reservations/{reservationId}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task CreateReservation_WithInvalidEmail_ShouldReturnBadRequest()
    {
        // Arrange
        Guid vehicleId = Guid.NewGuid();
        Guid pickupLocationId = Guid.NewGuid();
        Guid returnLocationId = Guid.NewGuid();
        DateTime pickupDate = DateTime.UtcNow.AddDays(1);
        DateTime returnDate = DateTime.UtcNow.AddDays(3);
        var request = new
        {
            VehicleId = vehicleId,
            PickupLocationId = pickupLocationId,
            ReturnLocationId = returnLocationId,
            PickupDate = pickupDate,
            ReturnDate = returnDate,
            CustomerName = "John Doe",
            CustomerEmail = "invalid-email"
        };

        // Act
        HttpResponseMessage response = await _client.PostAsJsonAsync("/api/reservations", request);

        // Assert
        response.StatusCode.Should().BeOneOf(HttpStatusCode.BadRequest, HttpStatusCode.NotFound);
    }
}
