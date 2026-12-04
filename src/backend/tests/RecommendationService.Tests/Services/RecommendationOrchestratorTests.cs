using FluentAssertions;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Moq;
using RecommendationService.Clients;
using RecommendationService.Configurations;
using RecommendationService.Models;
using RecommendationService.Services;
using Xunit;

namespace RecommendationService.Tests.Services;

public class RecommendationOrchestratorTests
{
    private readonly Mock<IInferenceClient> _inference = new();
    private readonly Mock<IVenueLocator> _venues = new();
    private readonly IGeoReRanker _reRanker;
    private readonly RecommendationOrchestrator _sut;
    private readonly GeoOptions _geoOptions = new() { ProximityWeight = 0.5, MaxConsideredDistanceKm = 100 };

    public RecommendationOrchestratorTests()
    {
        _reRanker = new GeoReRanker(new HaversineDistanceCalculator(), Options.Create(_geoOptions));
        _sut = new RecommendationOrchestrator(
            _inference.Object, _venues.Object, _reRanker,
            Options.Create(_geoOptions), NullLogger<RecommendationOrchestrator>.Instance);
    }

    [Fact]
    public async Task GetAsync_WithoutLocation_DoesNotCallVenueLocator()
    {
        _inference
            .Setup(c => c.GetRecommendationsAsync("u_42", 10, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new InferenceResponse("u_42", "item-based", 1,
                [new InferenceRecommendation("a", 0.9, 1)]));

        var result = await _sut.GetAsync("u_42", 10, null, null, CancellationToken.None);

        result.GeoApplied.Should().BeFalse();
        result.Items.Should().HaveCount(1);
        _venues.Verify(v => v.ResolveAsync(It.IsAny<IReadOnlyList<string>>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task GetAsync_WithLocationAndPositiveAlpha_ResolvesVenuesAndReRanks()
    {
        _inference
            .Setup(c => c.GetRecommendationsAsync("u_42", 10, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new InferenceResponse("u_42", "item-based", 2,
            [
                new InferenceRecommendation("item_far", 0.8, 1),
                new InferenceRecommendation("item_close", 0.8, 2),
            ]));
        _venues
            .Setup(v => v.ResolveAsync(It.IsAny<IReadOnlyList<string>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<VenueLocation>
            {
                new("item_far", "Teatro RJ", -22.9, -43.1),
                new("item_close", "Teatro SP", -23.5, -46.6),
            });

        var user = new Coordinates(-23.5, -46.6);  // perto do item_close
        var result = await _sut.GetAsync("u_42", 10, user, 0.5, CancellationToken.None);

        result.GeoApplied.Should().BeTrue();
        result.ProximityWeight.Should().Be(0.5);
        result.Items[0].ItemId.Should().Be("item_close");
    }

    [Fact]
    public async Task GetAsync_ZeroGeoWeight_DoesNotCallVenueLocator()
    {
        _inference
            .Setup(c => c.GetRecommendationsAsync("u_42", 10, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new InferenceResponse("u_42", "item-based", 1,
                [new InferenceRecommendation("a", 0.9, 1)]));

        var result = await _sut.GetAsync(
            "u_42", 10, new Coordinates(0, 0), proximityWeight: 0, CancellationToken.None);

        result.GeoApplied.Should().BeFalse();
        _venues.Verify(v => v.ResolveAsync(It.IsAny<IReadOnlyList<string>>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task GetAsync_NullProximityWeight_UsesAppSettingsDefault()
    {
        _inference
            .Setup(c => c.GetRecommendationsAsync("u_42", 10, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new InferenceResponse("u_42", "item-based", 1,
                [new InferenceRecommendation("a", 0.9, 1)]));
        _venues
            .Setup(v => v.ResolveAsync(It.IsAny<IReadOnlyList<string>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([new VenueLocation("a", "T", -23.5, -46.6)]);

        var result = await _sut.GetAsync(
            "u_42", 10, new Coordinates(-23.5, -46.6), proximityWeight: null, CancellationToken.None);

        result.ProximityWeight.Should().Be(_geoOptions.ProximityWeight);
    }

    [Fact]
    public async Task CompareAsync_ReturnsBothSidesAndStats()
    {
        _inference
            .Setup(c => c.GetRecommendationsAsync("u_42", 10, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new InferenceResponse("u_42", "item-based", 2,
            [
                new InferenceRecommendation("item_far", 0.8, 1),
                new InferenceRecommendation("item_close", 0.8, 2),
            ]));
        _venues
            .Setup(v => v.ResolveAsync(It.IsAny<IReadOnlyList<string>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<VenueLocation>
            {
                new("item_far", "Teatro RJ", -22.9, -43.1),
                new("item_close", "Teatro SP", -23.5, -46.6),
            });

        var result = await _sut.CompareAsync(
            "u_42", 10, new Coordinates(-23.5, -46.6), 0.5, CancellationToken.None);

        result.WithoutGeo.Items[0].ItemId.Should().Be("item_far");
        result.WithGeo.Items[0].ItemId.Should().Be("item_close");
        result.Stats.OverlapAtK.Should().Be(2);          // mesmos itens, ordem trocada
        result.Stats.RankChanges.Should().Be(2);         // ambos mudaram de posição
        result.Stats.AverageDistanceKmAfter
            .Should().BeLessThan(result.Stats.AverageDistanceKmBefore,
                "the order-weighted average should be lower — nearest items at the top");
    }

    [Fact]
    public void ComputeStats_CountsRankChangesCorrectly()
    {
        var without = new List<RankedItem>
        {
            new("a", 1, 0.9, 0.9, null, null, null),
            new("b", 2, 0.8, 0.8, null, null, null),
            new("c", 3, 0.7, 0.7, null, null, null),
        };
        var with = new List<RankedItem>
        {
            new("c", 1, 0.95, 0.7, 0.9, 5, null),   // mudou: 3 → 1
            new("a", 2, 0.85, 0.9, 0.6, 20, null),  // mudou: 1 → 2
            new("b", 3, 0.75, 0.8, 0.3, 50, null),  // mudou: 2 → 3
        };

        var stats = RecommendationOrchestrator.ComputeStats(without, with);

        stats.OverlapAtK.Should().Be(3);
        stats.RankChanges.Should().Be(3);
    }
}
