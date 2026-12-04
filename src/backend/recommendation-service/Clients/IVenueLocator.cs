using RecommendationService.Models;

namespace RecommendationService.Clients;

/// <summary>
/// Resolves the venue location of an item. Isolated in a separate port because the
/// current implementation (catalog + geocoder) may be replaced when the Postgres
/// schema gains lat/lon on the venues table — the orchestrator does not need to know the source.
/// </summary>
public interface IVenueLocator
{
    Task<IReadOnlyList<VenueLocation>> ResolveAsync(
        IReadOnlyList<string> itemIds, CancellationToken cancellationToken);
}
