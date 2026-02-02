namespace OutletRentalCars.Domain.Entities;
public class Market
{
    public Guid Id { get; private set; }
    public string CountryCode { get; private set; } = string.Empty;
    public string CountryName { get; private set; } = string.Empty;
    public string Currency { get; private set; } = string.Empty;
    public bool IsActive { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }
    private Market() { }
    private Market(Guid id, string countryCode, string countryName, string currency)
    {
        Id = id;
        CountryCode = countryCode;
        CountryName = countryName;
        Currency = currency;
        IsActive = true;
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }
    public static Market Create(string countryCode, string countryName, string currency)
    {
        if (string.IsNullOrWhiteSpace(countryCode))
            throw new ArgumentException("Country code cannot be empty", nameof(countryCode));
        if (string.IsNullOrWhiteSpace(countryName))
            throw new ArgumentException("Country name cannot be empty", nameof(countryName));
        if (string.IsNullOrWhiteSpace(currency))
            throw new ArgumentException("Currency cannot be empty", nameof(currency));
        return new Market(Guid.NewGuid(), countryCode.ToUpperInvariant(), countryName, currency.ToUpperInvariant());
    }
    public void Activate()
    {
        IsActive = true;
        UpdatedAt = DateTime.UtcNow;
    }
    public void Deactivate()
    {
        IsActive = false;
        UpdatedAt = DateTime.UtcNow;
    }
}