using Microsoft.Extensions.Options;
using RecommendationService.Clients;
using RecommendationService.Configurations;
using RecommendationService.Models;

namespace RecommendationService.Services;

/// <summary>
/// Single entry point of the read path (Architecture §6, path 3):
///   1) busca o top-N do inference-service (lookup O(1) no Mongo)
///   2) resolves the venue locations (catalog + geocoder, with cache)
///   3) aplica re-ranking geo no recommendation-service
///   4) returns the enriched list to the API
/// </summary>
public sealed class RecommendationOrchestrator : IRecommendationOrchestrator
{
    private readonly IInferenceClient _inference;
    private readonly IVenueLocator _venueLocator;
    private readonly IGeoReRanker _reRanker;
    private readonly GeoOptions _options;
    private readonly ILogger<RecommendationOrchestrator> _logger;

    public RecommendationOrchestrator(
        IInferenceClient inference, IVenueLocator venueLocator, IGeoReRanker reRanker,
        IOptions<GeoOptions> options, ILogger<RecommendationOrchestrator> logger)
    {
        _inference = inference;
        _venueLocator = venueLocator;
        _reRanker = reRanker;
        _options = options.Value;
        _logger = logger;
    }

    public async Task<RecommendationsApiResponse> GetAsync(
        string userId, int top, Coordinates? userLocation, double? proximityWeight,
        CancellationToken cancellationToken)
    {
        var alpha = ResolveAlpha(proximityWeight);
        var inference = await _inference.GetRecommendationsAsync(userId, top, cancellationToken);

        var geoApplied = userLocation is not null && alpha > 0 && inference.Items.Count > 0;
        var venues = geoApplied
            ? await ResolveVenuesAsync(inference.Items, cancellationToken)
            : new Dictionary<string, VenueLocation>(0);

        var ranked = _reRanker.ReRank(inference.Items, venues, userLocation, alpha);

        return new RecommendationsApiResponse(
            UserId: userId,
            Strategy: inference.Strategy,
            Count: ranked.Count,
            GeoApplied: geoApplied,
            ProximityWeight: alpha,
            Items: ranked.Select(r => new RecommendationItemDto(
                r.ItemId, r.Rank, r.FinalScore, r.ScoreKnn,
                r.ProximityScore, r.DistanceKm, r.Venue)).ToList());
    }

    public async Task<GeoComparisonResponse> CompareAsync(
        string userId, int top, Coordinates userLocation, double? proximityWeight,
        CancellationToken cancellationToken)
    {
        var alpha = ResolveAlpha(proximityWeight);
        var inference = await _inference.GetRecommendationsAsync(userId, top, cancellationToken);
        var venues = await ResolveVenuesAsync(inference.Items, cancellationToken);

        // Without geo: α=0 → keeps original order (but still attaches distance for the comparison)
        var without = _reRanker.ReRank(inference.Items, venues, userLocation, 0);
        var with = _reRanker.ReRank(inference.Items, venues, userLocation, alpha);

        return new GeoComparisonResponse(
            UserId: userId,
            ProximityWeight: alpha,
            WithoutGeo: new GeoComparisonSide(inference.Strategy, ToDto(without)),
            WithGeo: new GeoComparisonSide(inference.Strategy, ToDto(with)),
            Stats: ComputeStats(without, with));
    }

    private double ResolveAlpha(double? weight) =>
        Math.Clamp(weight ?? _options.ProximityWeight, 0.0, 1.0);

    private async Task<IReadOnlyDictionary<string, VenueLocation>> ResolveVenuesAsync(
        IReadOnlyList<InferenceRecommendation> items, CancellationToken cancellationToken)
    {
        if (items.Count == 0) return new Dictionary<string, VenueLocation>(0);

        var ids = items.Select(i => i.ItemId).ToList();
        var resolved = await _venueLocator.ResolveAsync(ids, cancellationToken);
        return resolved.ToDictionary(v => v.ItemId);
    }

    internal static IReadOnlyList<RecommendationItemDto> ToDto(IReadOnlyList<RankedItem> items) =>
        items.Select(r => new RecommendationItemDto(
            r.ItemId, r.Rank, r.FinalScore, r.ScoreKnn,
            r.ProximityScore, r.DistanceKm, r.Venue)).ToList();

    internal static GeoComparisonStats ComputeStats(
        IReadOnlyList<RankedItem> without, IReadOnlyList<RankedItem> with)
    {
        var beforeIds = without.Select(r => r.ItemId).ToHashSet();
        var afterIds = with.Select(r => r.ItemId).ToHashSet();
        var overlap = beforeIds.Intersect(afterIds).Count();

        // Rank-weighted average (1/rank): the top item weighs more. Without it, two
        // rankings with the SAME items in a different order would have the same average —
        // useless to show the impact of geo re-ranking. With the weighting, the ranking
        // that puts nearby items at the top has a lower average.
        double AvgDistance(IReadOnlyList<RankedItem> list)
        {
            double sumWeighted = 0, sumWeights = 0;
            foreach (var r in list.Where(r => r.DistanceKm is not null))
            {
                var w = 1.0 / r.Rank;
                sumWeighted += w * r.DistanceKm!.Value;
                sumWeights += w;
            }
            return sumWeights == 0 ? 0 : sumWeighted / sumWeights;
        }

        // RankChanges: how many items changed position between the two rankings.
        var beforeMap = without.ToDictionary(r => r.ItemId, r => r.Rank);
        var rankChanges = with.Count(r =>
            beforeMap.TryGetValue(r.ItemId, out var b) && b != r.Rank);

        return new GeoComparisonStats(overlap, AvgDistance(without), AvgDistance(with), rankChanges);
    }
}
