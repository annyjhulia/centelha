namespace RecommendationService.Configurations;

/// <summary>
/// Geographic re-ranking configuration (Architecture §4 — geo as ranking,
/// never as a hard filter: "Nearby recommendations get priority WITHOUT excluding
/// itens relevantes distantes").
/// </summary>
public sealed class GeoOptions
{
    /// <summary>
    /// α ∈ [0, 1]. Weight of proximity in the formula
    /// <c>score_final = (1−α)·score_knn_norm + α·proximity_norm</c>.
    /// α=0 → disables it (original ranking). α=1 → ranking by distance only.
    /// </summary>
    public double ProximityWeight { get; init; } = 0.3;

    /// <summary>
    /// Distance (km) used to normalize proximity. Anything above is treated as
    /// "maximum distance" (proximity=0). 100 km covers a metropolitan area with room to spare.
    /// </summary>
    public double MaxConsideredDistanceKm { get; init; } = 100;

    /// <summary>TTL of the cache of coordinates resolved by the geocoder.</summary>
    public int GeocoderCacheMinutes { get; init; } = 1440;

    /// <summary>User-Agent required by Nominatim (usage policy).</summary>
    public string GeocoderUserAgent { get; init; } = "AventuraApp/1.0";

    /// <summary>
    /// Geocoder search endpoint. Default: Nominatim/OpenStreetMap. Configurable to
    /// point to a stub (WireMock) in the integration tests, without hitting the real OSM.
    /// </summary>
    public string GeocoderBaseUrl { get; init; } = "https://nominatim.openstreetmap.org/search";
}
