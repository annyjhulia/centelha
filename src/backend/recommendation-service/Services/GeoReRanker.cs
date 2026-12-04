using Microsoft.Extensions.Options;
using RecommendationService.Configurations;
using RecommendationService.Models;

namespace RecommendationService.Services;

/// <summary>
/// Online re-ranking (Architecture §6 — read path). Formula:
///
///   score_final(i) = (1 − α) · norm(score_knn[i]) + α · proximity[i]
///
/// where norm is min-max over the raw top-N and proximity = 1 − clip(d / MaxKm, 0, 1).
///
/// Important decisions:
///   - α=0 or userLocation=null → shortcut: returns the original KNN order intact.
///   - Item sem coordenadas conhecidas → proximityScore=null e proximityComponent=0,
///     but the normalized score_knn still counts (it is not excluded). This satisfies
///     literalmente a issue: "sem excluir completamente itens relevantes distantes".
///   - Tie → keeps the original order (stability of the .NET sort).
/// </summary>
public sealed class GeoReRanker : IGeoReRanker
{
    private readonly IDistanceCalculator _distance;
    private readonly GeoOptions _options;

    public GeoReRanker(IDistanceCalculator distance, IOptions<GeoOptions> options)
    {
        _distance = distance;
        _options = options.Value;
    }

    public IReadOnlyList<RankedItem> ReRank(
        IReadOnlyList<InferenceRecommendation> items,
        IReadOnlyDictionary<string, VenueLocation> venues,
        Coordinates? userLocation,
        double proximityWeight)
    {
        var alpha = Math.Clamp(proximityWeight, 0.0, 1.0);

        // Shortcuts: no weight or no user location → original order. But we still
        // attach venue/distance if we can resolve them, for the client to display.
        if (items.Count == 0)
            return [];

        var venueOf = venues;
        var withRaw = items.Select(i =>
        {
            VenueLocation? v = venueOf.TryGetValue(i.ItemId, out var found) ? found : null;
            double? dist = (userLocation is not null && v?.Latitude is { } lat && v.Longitude is { } lon)
                ? _distance.DistanceKm(userLocation, new Coordinates(lat, lon))
                : null;
            return (Inference: i, Venue: v, Distance: dist);
        }).ToList();

        if (alpha == 0 || userLocation is null)
        {
            return withRaw
                .OrderBy(x => x.Inference.Rank)
                .Select((x, idx) => new RankedItem(
                    x.Inference.ItemId, idx + 1, x.Inference.Score,
                    x.Inference.Score, ProximityScore: null,
                    DistanceKm: x.Distance, Venue: x.Venue?.VenueName))
                .ToList();
        }

        // Min-max normalization of score_knn within the top-N itself.
        var knnMin = withRaw.Min(x => x.Inference.Score);
        var knnMax = withRaw.Max(x => x.Inference.Score);
        var knnRange = knnMax - knnMin;

        double NormalizeKnn(double s) => knnRange <= 1e-12 ? 1.0 : (s - knnMin) / knnRange;

        var rescored = withRaw.Select(x =>
        {
            var knnNorm = NormalizeKnn(x.Inference.Score);

            double? proximityScore = null;
            double knnTerm = (1 - alpha) * knnNorm;
            double finalScore;

            if (x.Distance is { } d)
            {
                // proximidade ∈ [0,1]; ponto colocado mesmo se d > MaxKm: proximity=0.
                var prox = 1.0 - Math.Clamp(d / _options.MaxConsideredDistanceKm, 0.0, 1.0);
                proximityScore = prox;
                finalScore = knnTerm + alpha * prox;
            }
            else
            {
                // No coordinates → neutral geo component (0). Does NOT penalize the item:
                // it competes on the knn part already counting (1-α). This is exactly what
                // a issue pede: "sem excluir completamente itens relevantes distantes".
                finalScore = knnTerm;
            }

            return (Item: x, KnnNorm: knnNorm, ProximityScore: proximityScore, FinalScore: finalScore);
        });

        return rescored
            .OrderByDescending(r => r.FinalScore)
            .Select((r, idx) => new RankedItem(
                r.Item.Inference.ItemId,
                idx + 1,
                r.FinalScore,
                r.Item.Inference.Score,
                r.ProximityScore,
                r.Item.Distance,
                r.Item.Venue?.VenueName))
            .ToList();
    }
}
