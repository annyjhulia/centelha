using System.Globalization;
using System.Text.Json;
using CatalogService.Models;

namespace CatalogService.Services;

/// <summary>
/// IGeocodingService implementation using the free Nominatim (OpenStreetMap) API.
/// Usage policy: maximum 1 request/second — respected via a configurable Task.Delay.
/// Docs: https://nominatim.org/release-docs/develop/api/Search/
/// </summary>
public class NominatimGeocodingService : IGeocodingService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<NominatimGeocodingService> _logger;
    private readonly string _baseUrl;
    private readonly int _rateLimitDelayMs;

    // Nominatim requires a User-Agent identifying the application
    private const string UserAgent = "AventuraApp/1.0 (inteli.edu.br)";

    public NominatimGeocodingService(
        HttpClient httpClient,
        ILogger<NominatimGeocodingService> logger,
        IConfiguration configuration)
    {
        _httpClient = httpClient;
        _httpClient.DefaultRequestHeaders.UserAgent.ParseAdd(UserAgent);
        _logger = logger;
        _baseUrl = configuration["Nominatim:BaseUrl"] ?? "https://nominatim.openstreetmap.org/search";
        _rateLimitDelayMs = int.TryParse(configuration["Nominatim:RateLimitDelayMs"], out var delay) ? delay : 1000;
    }

    public async Task<GeoCoordinates?> GetCoordinatesAsync(string locationText)
    {
        try
        {
            // Respects the Nominatim policy: maximum 1 req/second (configurable for tests)
            if (_rateLimitDelayMs > 0)
                await Task.Delay(_rateLimitDelayMs);

            var url = $"{_baseUrl}?q={Uri.EscapeDataString(locationText)}&format=json&limit=1&countrycodes=br";

            _logger.LogInformation("[Nominatim] Looking up coordinates for: {LocationText}", locationText);

            var response = await _httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();

            // Uses JsonDocument to avoid depending on a private type during deserialization
            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;

            if (root.ValueKind != JsonValueKind.Array || root.GetArrayLength() == 0)
            {
                _logger.LogWarning("[Nominatim] No result found for: {LocationText}", locationText);
                return null;
            }

            var first = root[0];
            if (!double.TryParse(first.GetProperty("lat").GetString(), NumberStyles.Float, CultureInfo.InvariantCulture, out var lat) ||
                !double.TryParse(first.GetProperty("lon").GetString(), NumberStyles.Float, CultureInfo.InvariantCulture, out var lng))
            {
                _logger.LogWarning("[Nominatim] Invalid coordinates for: {LocationText}", locationText);
                return null;
            }

            var displayName = first.GetProperty("display_name").GetString() ?? string.Empty;

            return new GeoCoordinates(lat, lng, displayName);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "[Nominatim] Error looking up coordinates for: {LocationText}", locationText);
            return null;
        }
    }
}
