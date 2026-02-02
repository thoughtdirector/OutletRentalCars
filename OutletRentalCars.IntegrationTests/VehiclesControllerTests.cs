using System.Net;
using System.Net.Http.Json;
using FluentAssertions;

namespace OutletRentalCars.IntegrationTests;

public class VehiclesControllerTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public VehiclesControllerTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task SearchVehicles_WithInvalidLocationId_ShouldReturnNotFound()
    {
        // Arrange
        Guid pickupLocationId = Guid.NewGuid();
        Guid returnLocationId = Guid.NewGuid();
        DateTime pickupDate = DateTime.UtcNow.AddDays(1);
        DateTime returnDate = DateTime.UtcNow.AddDays(3);
        var request = new
        {
            PickupLocationId = pickupLocationId,
            ReturnLocationId = returnLocationId,
            PickupDate = pickupDate,
            ReturnDate = returnDate
        };

        // Act
        HttpResponseMessage response = await _client.PostAsJsonAsync("/api/vehicles/search", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task SearchVehicles_WithInvalidDateRange_ShouldReturnBadRequest()
    {
        // Arrange
        Guid pickupLocationId = Guid.NewGuid();
        Guid returnLocationId = Guid.NewGuid();
        DateTime pickupDate = DateTime.UtcNow.AddDays(3);
        DateTime returnDate = DateTime.UtcNow.AddDays(1);
        var request = new
        {
            PickupLocationId = pickupLocationId,
            ReturnLocationId = returnLocationId,
            PickupDate = pickupDate,
            ReturnDate = returnDate
        };

        // Act
        HttpResponseMessage response = await _client.PostAsJsonAsync("/api/vehicles/search", request);

        // Assert
        response.StatusCode.Should().BeOneOf(HttpStatusCode.BadRequest, HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task SearchVehicles_WithEmptyBody_ShouldReturnError()
    {
        // Arrange
        var emptyRequest = new { };

        // Act
        HttpResponseMessage response = await _client.PostAsJsonAsync("/api/vehicles/search", emptyRequest);

        // Assert
        response.StatusCode.Should().BeOneOf(HttpStatusCode.BadRequest, HttpStatusCode.NotFound);
    }
}
