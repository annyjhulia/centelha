namespace RecommendationService.Services;

public interface IGeocoder
{
    Task<Coordinates?> GeocodeAsync(string locationText, CancellationToken cancellationToken);
}

public sealed record Coordinates(double Latitude, double Longitude);
