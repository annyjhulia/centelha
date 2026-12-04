using CatalogService.Models;

namespace CatalogService.Services;

/// <summary>
/// Contract of the geocoding service.
/// A interface permite trocar o provedor de geocoding
/// without changing the controller or the cache — Strategy pattern.
/// </summary>
public interface IGeocodingService
{
    /// <summary>
    /// Looks up the geographic coordinates of a venue by name and/or address.
    /// Returns null if Nominatim does not find the address.
    /// </summary>
    Task<GeoCoordinates?> GetCoordinatesAsync(string locationText);
}
