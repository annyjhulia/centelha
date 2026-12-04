using System.Net.Http.Json;
using System.Text.Json;
using RecommendationService.Models;
using RecommendationService.Services;

namespace RecommendationService.Clients;

/// <summary>
/// Default IVenueLocator implementation: tries to resolve the venue name via catalog
/// (GET /shows/{id} ou GET /shows/source/{sourceItemId}), e dali resolve as coordenadas via geocoder (Nominatim com
/// cache). Failures (nonexistent item, geocoder miss, timeout) become a VenueLocation with
/// lat/lon nulos — o orquestrador trata como "sem ganho geo" para aquele item, sem
/// dropping it from the top-N (Architecture §4: never exclude, only rank).
/// </summary>
public sealed class CatalogVenueLocator : IVenueLocator
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    private readonly HttpClient _http;
    private readonly IGeocoder _geocoder;
    private readonly ILogger<CatalogVenueLocator> _logger;

    public CatalogVenueLocator(HttpClient http, IGeocoder geocoder, ILogger<CatalogVenueLocator> logger)
    {
        _http = http;
        _geocoder = geocoder;
        _logger = logger;
    }

    public async Task<IReadOnlyList<VenueLocation>> ResolveAsync(
        IReadOnlyList<string> itemIds, CancellationToken cancellationToken)
    {
        var locations = new List<VenueLocation>(itemIds.Count);
        foreach (var itemId in itemIds)
        {
            var venue = await TryGetVenueAsync(itemId, cancellationToken);
            if (string.IsNullOrWhiteSpace(venue))
            {
                locations.Add(new VenueLocation(itemId, null, null, null));
                continue;
            }

            var coords = await _geocoder.GeocodeAsync(venue, cancellationToken);
            locations.Add(new VenueLocation(itemId, venue, coords?.Latitude, coords?.Longitude));
        }
        return locations;
    }

    private async Task<string?> TryGetVenueAsync(string itemId, CancellationToken cancellationToken)
    {
        try
        {
            var path = BuildCatalogPath(itemId);
            if (path is null) return null;

            var response = await _http.GetAsync(path, cancellationToken);
            if (!response.IsSuccessStatusCode) return null;

            var doc = await response.Content.ReadFromJsonAsync<JsonElement>(Json, cancellationToken);
            // ShowResponse/ShowDetailResponse.Venues (array) — ver CatalogService.Models.
            if (!doc.TryGetProperty("venues", out var venues) || venues.ValueKind != JsonValueKind.Array)
            {
                return null;
            }

            foreach (var venue in venues.EnumerateArray())
            {
                if (venue.TryGetProperty("name", out var name) && name.ValueKind == JsonValueKind.String)
                {
                    return name.GetString();
                }
            }

            return null;
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Catalog lookup falhou para itemId={ItemId}", itemId);
            return null;
        }
    }

    private static string? BuildCatalogPath(string itemId)
    {
        if (Guid.TryParse(itemId, out var guid)) return $"shows/{guid}";
        return int.TryParse(itemId, out var sourceItemId) ? $"shows/source/{sourceItemId}" : null;
    }
}
