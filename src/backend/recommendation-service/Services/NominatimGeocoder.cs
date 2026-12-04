using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using RecommendationService.Configurations;

namespace RecommendationService.Services;

/// <summary>
/// Online geocoder via Nominatim (OpenStreetMap), with in-memory cache — fulfilling the
/// Phase 2 decision: "Compute online via geocoder, without persisting lat/lon in the schema".
/// The cache is essential: Nominatim usage policy is max 1 req/second, and without a cache
/// each /recommendations request would fire N round-trips and blow the quota.
/// </summary>
public sealed class NominatimGeocoder : IGeocoder
{
    private readonly HttpClient _http;
    private readonly IMemoryCache _cache;
    private readonly GeoOptions _options;
    private readonly ILogger<NominatimGeocoder> _logger;

    public NominatimGeocoder(
        HttpClient http, IMemoryCache cache,
        IOptions<GeoOptions> options, ILogger<NominatimGeocoder> logger)
    {
        _http = http;
        _cache = cache;
        _options = options.Value;
        _logger = logger;

        if (!_http.DefaultRequestHeaders.UserAgent.Any())
            _http.DefaultRequestHeaders.UserAgent.ParseAdd(_options.GeocoderUserAgent);
    }

    public async Task<Coordinates?> GeocodeAsync(string locationText, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(locationText)) return null;

        var key = $"geo:{locationText.ToLowerInvariant().Trim()}";
        if (_cache.TryGetValue<Coordinates?>(key, out var cached)) return cached;

        var url = $"{_options.GeocoderBaseUrl}?q={Uri.EscapeDataString(locationText)}&format=json&limit=1&countrycodes=br";
        try
        {
            using var response = await _http.GetAsync(url, cancellationToken);
            if (!response.IsSuccessStatusCode) return CacheAndReturn(key, null);

            var raw = await response.Content.ReadFromJsonAsync<List<NominatimResult>>(cancellationToken: cancellationToken);
            if (raw is null || raw.Count == 0) return CacheAndReturn(key, null);

            var first = raw[0];
            if (!double.TryParse(first.Lat, NumberStyles.Float, CultureInfo.InvariantCulture, out var lat) ||
                !double.TryParse(first.Lon, NumberStyles.Float, CultureInfo.InvariantCulture, out var lon))
                return CacheAndReturn(key, null);

            return CacheAndReturn(key, new Coordinates(lat, lon));
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Nominatim falhou para {LocationText}", locationText);
            return CacheAndReturn(key, null);  // cacheia falha por menos tempo, mas evita loop
        }
    }

    private Coordinates? CacheAndReturn(string key, Coordinates? value)
    {
        // Cacheia tanto sucesso quanto null (negative caching) — evita re-tentar um
        // nonexistent address on every request.
        _cache.Set(key, value, TimeSpan.FromMinutes(_options.GeocoderCacheMinutes));
        return value;
    }

    private sealed class NominatimResult
    {
        [JsonPropertyName("lat")] public string Lat { get; set; } = "";
        [JsonPropertyName("lon")] public string Lon { get; set; } = "";
    }
}
