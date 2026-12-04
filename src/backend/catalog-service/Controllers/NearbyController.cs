using CatalogService.Cache;
using CatalogService.Clients;
using CatalogService.Models;
using CatalogService.Services;
using Microsoft.AspNetCore.Mvc;

namespace CatalogService.Controllers;

/// <summary>
/// Endpoint to fetch theaters near the user location.
/// Receives lat/lng captured on mobile and returns theaters ordered by distance.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class NearbyController : ControllerBase
{
    private readonly IDatabaseApiClient _databaseApiClient;
    private readonly IGeocodingService _geocodingService;
    private readonly VhsCache _cache;
    private readonly ILogger<NearbyController> _logger;

    public NearbyController(
        IDatabaseApiClient databaseApiClient,
        IGeocodingService geocodingService,
        VhsCache cache,
        ILogger<NearbyController> logger)
    {
        _databaseApiClient = databaseApiClient;
        _geocodingService = geocodingService;
        _cache = cache;
        _logger = logger;
    }

    /// <summary>
    /// Returns theaters near the given coordinate, ordered by distance.
    /// </summary>
    /// <param name="lat">User latitude (captured on mobile)</param>
    /// <param name="lng">User longitude (captured on mobile)</param>
    /// <param name="radiusKm">Search radius in km (default: 50km)</param>
    [HttpGet]
    [ProducesResponseType(typeof(List<NearbyTheaterDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetNearby(
        [FromQuery] double lat,
        [FromQuery] double lng,
        [FromQuery] double radiusKm = 50)
    {
        if (!IsValidCoordinates(lat, lng))
            return BadRequest(new { error = "Invalid coordinates." });

        if (radiusKm <= 0)
            return BadRequest(new { error = "Raio de busca deve ser maior que zero." });

        _logger.LogInformation("[NearbyController] Looking up theaters near lat={Lat}, lng={Lng}, raio={Radius}km", lat, lng, radiusKm);

        var results = new List<NearbyTheaterDto>();
        IReadOnlyCollection<VenueCandidate> venues;

        try
        {
            venues = await LoadCatalogVenuesAsync();
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "[NearbyController] Database API unavailable when fetching real venues");
            return StatusCode(StatusCodes.Status502BadGateway, new { error = "Database API is currently unavailable." });
        }

        foreach (var venue in venues)
        {
            var coords = await ResolveCoordinatesAsync(venue);

            if (coords == null)
            {
                _logger.LogWarning("[NearbyController] Coordinates not found for venue: {Venue}", venue.Name);
                continue;
            }

            var distanceKm = CalculateDistanceKm(lat, lng, coords.Lat, coords.Lng);

            if (distanceKm <= radiusKm)
            {
                results.Add(new NearbyTheaterDto
                {
                    Id               = venue.Id.ToString(),
                    Name             = venue.Name,
                    Address          = venue.Address,
                    Latitude         = coords.Lat,
                    Longitude        = coords.Lng,
                    DistanceKm       = Math.Round(distanceKm, 2),
                    FormattedAddress = coords.FormattedAddress,
                });
            }
        }

        var ordered = results.OrderBy(t => t.DistanceKm).ToList();

        _logger.LogInformation("[NearbyController] {Count} teatro(s) encontrado(s) no raio de {Radius}km", ordered.Count, radiusKm);

        return Ok(ordered);
    }

    private async Task<IReadOnlyCollection<VenueCandidate>> LoadCatalogVenuesAsync()
    {
        var venues = await _databaseApiClient.GetAventuraVenuesAsync();
        var uniqueVenues = new Dictionary<string, VenueCandidate>(StringComparer.OrdinalIgnoreCase);

        foreach (var venue in venues)
        {
            if (string.IsNullOrWhiteSpace(venue.Name) && string.IsNullOrWhiteSpace(venue.Address))
                continue;

            var key = venue.Id != Guid.Empty
                ? venue.Id.ToString("N")
                : NormalizeCachePart($"{venue.Name}|{venue.Address}");

            uniqueVenues.TryAdd(key, new VenueCandidate(
                venue.Id,
                venue.Name?.Trim() ?? string.Empty,
                venue.Address?.Trim() ?? string.Empty));
        }

        return uniqueVenues.Values;
    }

    private async Task<GeoCoordinates?> ResolveCoordinatesAsync(VenueCandidate venue)
    {
        foreach (var query in BuildGeocodingQueries(venue))
        {
            var cacheKey = $"geocoding:venue:{venue.Id:N}:{NormalizeCachePart(query)}";
            var coords = await _cache.GetOrSetAsync(
                cacheKey,
                () => _geocodingService.GetCoordinatesAsync(query)
            );

            if (coords is not null)
                return coords;
        }

        return null;
    }

    private static bool IsValidCoordinates(double lat, double lng)
    {
        if (lat == 0 && lng == 0) return false;
        return lat is >= -90 and <= 90 && lng is >= -180 and <= 180;
    }

    private static IEnumerable<string> BuildGeocodingQueries(VenueCandidate venue)
    {
        if (!string.IsNullOrWhiteSpace(venue.Address))
            yield return venue.Address;

        if (!string.IsNullOrWhiteSpace(venue.Name) &&
            !string.Equals(venue.Name, venue.Address, StringComparison.OrdinalIgnoreCase))
        {
            yield return venue.Name;
        }
    }

    private static string NormalizeCachePart(string value) =>
        value.Trim().ToLowerInvariant().Replace(' ', '-');

    // ─── Haversine formula ────────────────────────────────────────────────────
    // Computes the distance in km between two geographic points.

    private static double CalculateDistanceKm(double lat1, double lng1, double lat2, double lng2)
    {
        const double R = 6371; // raio da Terra em km
        var dLat = ToRad(lat2 - lat1);
        var dLng = ToRad(lng2 - lng1);

        var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2)
              + Math.Cos(ToRad(lat1)) * Math.Cos(ToRad(lat2))
              * Math.Sin(dLng / 2) * Math.Sin(dLng / 2);

        var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
        return R * c;
    }

    private static double ToRad(double deg) => deg * (Math.PI / 180);

    private sealed record VenueCandidate(Guid Id, string Name, string Address);
}
