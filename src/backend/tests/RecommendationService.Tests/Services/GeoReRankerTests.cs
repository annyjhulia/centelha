using FluentAssertions;
using Microsoft.Extensions.Options;
using RecommendationService.Configurations;
using RecommendationService.Models;
using RecommendationService.Services;
using Xunit;

namespace RecommendationService.Tests.Services;

public class GeoReRankerTests
{
    private readonly GeoReRanker _sut;
    private readonly GeoOptions _options = new() { MaxConsideredDistanceKm = 100 };

    public GeoReRankerTests()
    {
        _sut = new GeoReRanker(new HaversineDistanceCalculator(), Options.Create(_options));
    }

    private static readonly Coordinates UserSP = new(-23.5505, -46.6333);
    private static readonly Coordinates SPSimilar = new(-23.5510, -46.6340);  // mesmo centro de SP
    private static readonly Coordinates RJ = new(-22.9068, -43.1729);          // ~360 km

    /// <summary>Top-N "raw" do KNN com 2 itens: item_close tem score alto e fica perto;
    /// item_far has an IDENTICAL score but is far away — exercises only the geo tiebreak.</summary>
    private static List<InferenceRecommendation> SampleItems() => new()
    {
        new("item_far", 0.8, 1),
        new("item_close", 0.8, 2),
    };

    private static Dictionary<string, VenueLocation> SampleVenues() => new()
    {
        ["item_far"] = new VenueLocation("item_far", "Teatro RJ", RJ.Latitude, RJ.Longitude),
        ["item_close"] = new VenueLocation("item_close", "Teatro SP", SPSimilar.Latitude, SPSimilar.Longitude),
    };

    [Fact]
    public void ReRank_AlphaZero_KeepsOriginalOrder()
    {
        var result = _sut.ReRank(SampleItems(), SampleVenues(), UserSP, proximityWeight: 0);

        result.Select(r => r.ItemId).Should().Equal("item_far", "item_close");
        result.All(r => r.ProximityScore is null).Should().BeTrue("α=0 desliga o componente geo");
    }

    [Fact]
    public void ReRank_WithoutUserLocation_KeepsOriginalOrder()
    {
        var result = _sut.ReRank(SampleItems(), SampleVenues(), userLocation: null, proximityWeight: 0.5);

        result.Select(r => r.ItemId).Should().Equal("item_far", "item_close");
    }

    [Fact]
    public void ReRank_PositiveAlpha_NearestItemMovesUpInRanking()
    {
        // Mesmo score_knn nos dois → tudo decide pela proximidade.
        var result = _sut.ReRank(SampleItems(), SampleVenues(), UserSP, proximityWeight: 0.5);

        result[0].ItemId.Should().Be("item_close");
        result[1].ItemId.Should().Be("item_far");
    }

    [Fact]
    public void ReRank_AlphaOne_OrdersOnlyByProximity()
    {
        // α=1 → score_knn is fully ignored, even if it is much larger on the far item.
        var items = new List<InferenceRecommendation>
        {
            new("item_far", 0.99, 1),     // score_knn altíssimo
            new("item_close", 0.10, 2),   // score_knn baixo
        };
        var result = _sut.ReRank(items, SampleVenues(), UserSP, proximityWeight: 1.0);

        result[0].ItemId.Should().Be("item_close");
    }

    [Fact]
    public void ReRank_ItemWithoutCoordinates_IsNotExcluded_NorPenalized_BeyondMissingGeo()
    {
        // Issue: "sem excluir completamente itens relevantes distantes".
        // Here item_no_coords has no known venue. It MUST appear in the result.
        var items = new List<InferenceRecommendation>
        {
            new("item_no_coords", 1.0, 1),  // score alto, sem coordenadas
            new("item_close", 0.5, 2),      // score baixo, perto
        };
        var venues = new Dictionary<string, VenueLocation>
        {
            ["item_close"] = new("item_close", "Teatro SP", SPSimilar.Latitude, SPSimilar.Longitude),
            ["item_no_coords"] = new("item_no_coords", "Teatro Desconhecido", null, null),
        };

        var result = _sut.ReRank(items, venues, UserSP, proximityWeight: 0.5);

        result.Should().HaveCount(2, "no item may be excluded");
        result.Select(r => r.ItemId).Should().Contain("item_no_coords");
        result.Single(r => r.ItemId == "item_no_coords").ProximityScore.Should().BeNull();
    }

    [Fact]
    public void ReRank_ItemAtMaxLimit_ReceivesZeroProximity()
    {
        // Item well beyond MaxConsideredDistanceKm → proximity=0 (clip), does not go negative.
        var items = new List<InferenceRecommendation> { new("item_far", 1.0, 1) };
        var veryFar = new VenueLocation("item_far", "Antípoda", 0, 180);
        var venues = new Dictionary<string, VenueLocation> { ["item_far"] = veryFar };

        var result = _sut.ReRank(items, venues, UserSP, proximityWeight: 0.5);

        result.Single().ProximityScore.Should().Be(0);
    }

    [Fact]
    public void ReRank_RanksSequenciaisIniciandoEm1()
    {
        var result = _sut.ReRank(SampleItems(), SampleVenues(), UserSP, proximityWeight: 0.5);
        result.Select(r => r.Rank).Should().Equal(Enumerable.Range(1, result.Count));
    }

    [Fact]
    public void ReRank_PreservesOriginalKnnScoreInOutput()
    {
        var result = _sut.ReRank(SampleItems(), SampleVenues(), UserSP, proximityWeight: 0.5);
        result.Single(r => r.ItemId == "item_far").ScoreKnn.Should().Be(0.8);
        result.Single(r => r.ItemId == "item_close").ScoreKnn.Should().Be(0.8);
    }

    [Fact]
    public void ReRank_EmptyList_ReturnsEmpty()
    {
        _sut.ReRank([], new Dictionary<string, VenueLocation>(), UserSP, 0.5).Should().BeEmpty();
    }

    [Theory]
    [InlineData(-0.5, 0.0)]   // clamp inferior
    [InlineData(1.5, 1.0)]    // clamp superior
    public void ReRank_ClampsAlphaOutOfRange(double alphaIn, double alphaUsedSignal)
    {
        // We cannot inspect α internally, but we can see the effect:
        // α<=0 → original order; α>=1 → orders by geo only.
        var result = _sut.ReRank(SampleItems(), SampleVenues(), UserSP, proximityWeight: alphaIn);

        if (alphaUsedSignal == 0.0)
            result.Select(r => r.ItemId).Should().Equal("item_far", "item_close");
        else
            result[0].ItemId.Should().Be("item_close");
    }
}
