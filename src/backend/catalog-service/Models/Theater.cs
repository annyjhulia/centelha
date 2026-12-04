namespace CatalogService.Models;

/// <summary>
/// Response DTO for the nearby theaters endpoint.
/// Includes coordinates returned by Nominatim and the computed distance.
/// </summary>
public class NearbyTheaterDto
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public double DistanceKm { get; set; }
    public string FormattedAddress { get; set; } = string.Empty;
}
