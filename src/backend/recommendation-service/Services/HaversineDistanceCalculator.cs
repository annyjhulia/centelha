namespace RecommendationService.Services;

/// <summary>
/// Haversine — "great-circle" distance over a sphere of mean Earth radius.
/// Precision sufficient for urban/metropolitan use (error &lt; 0.5%). For proximity
/// ranking of theaters this is more than enough; using Vincenty (WGS-84 ellipsoid)
/// would be excessive precision.
/// </summary>
public sealed class HaversineDistanceCalculator : IDistanceCalculator
{
    private const double EarthRadiusKm = 6371.0088;

    public double DistanceKm(Coordinates a, Coordinates b)
    {
        var lat1 = ToRadians(a.Latitude);
        var lat2 = ToRadians(b.Latitude);
        var dLat = ToRadians(b.Latitude - a.Latitude);
        var dLon = ToRadians(b.Longitude - a.Longitude);

        var h = Math.Sin(dLat / 2) * Math.Sin(dLat / 2)
              + Math.Cos(lat1) * Math.Cos(lat2)
              * Math.Sin(dLon / 2) * Math.Sin(dLon / 2);

        return 2 * EarthRadiusKm * Math.Asin(Math.Min(1, Math.Sqrt(h)));
    }

    private static double ToRadians(double degrees) => degrees * Math.PI / 180.0;
}
