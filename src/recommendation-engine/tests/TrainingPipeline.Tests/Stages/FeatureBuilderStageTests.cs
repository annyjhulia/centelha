using FluentAssertions;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using TrainingPipeline.Configurations;
using TrainingPipeline.Models;
using TrainingPipeline.Stages;
using Xunit;

namespace TrainingPipeline.Tests.Stages;

public class FeatureBuilderStageTests
{
    private static WeightOptions DefaultWeights() => new();

    private static RawInteraction Make(string user, string type, string? eventId, long? durationMs = null) =>
        new(user, type, DateTime.UtcNow, eventId, "sess", durationMs, null, null, null, null);

    [Fact]
    public void WeightFor_MapsEachTypeCorrectly()
    {
        var w = DefaultWeights();
        FeatureBuilderStage.WeightFor(Make("u", "view", "x"), w).Should().Be(1.0);
        FeatureBuilderStage.WeightFor(Make("u", "click", "x"), w).Should().Be(2.0);
        FeatureBuilderStage.WeightFor(Make("u", "favorite", "x"), w).Should().Be(4.0);
        FeatureBuilderStage.WeightFor(Make("u", "buyLink", "x"), w).Should().Be(5.0);
    }

    [Fact]
    public void WeightFor_UnknownType_ReturnsZero()
    {
        FeatureBuilderStage.WeightFor(Make("u", "scroll", "x"), DefaultWeights()).Should().Be(0);
    }

    [Fact]
    public void WeightFor_Dwell_AppliesCappedLog()
    {
        var w = DefaultWeights();

        // 1s → 1 + log1p(1) ≈ 1.693
        FeatureBuilderStage.WeightFor(Make("u", "dwell", "x", 1_000), w)
            .Should().BeApproximately(1 + Math.Log(2), 1e-6);

        // 1h → log1p(3600) ≈ 8.19 > DwellLogCap=3 → 1+3=4
        FeatureBuilderStage.WeightFor(Make("u", "dwell", "x", 3_600_000), w).Should().Be(4.0);

        // 0ms → 0
        FeatureBuilderStage.WeightFor(Make("u", "dwell", "x", 0), w).Should().Be(0);
    }

    [Fact]
    public void AggregateWeights_SumsWeightsByUserItemPair()
    {
        var interactions = new List<RawInteraction>
        {
            Make("u1", "view", "A"),                // +1
            Make("u1", "click", "A"),               // +2  → A: 3
            Make("u1", "buyLink", "B"),             // +5  → B: 5
            Make("u2", "favorite", "A"),            // +4  → u2.A: 4
        };

        var agg = FeatureBuilderStage.AggregateWeights(interactions, DefaultWeights());

        agg[("u1", "A")].Should().Be(3.0);
        agg[("u1", "B")].Should().Be(5.0);
        agg[("u2", "A")].Should().Be(4.0);
    }

    [Fact]
    public void AggregateWeights_IgnoresEventsWithoutEventId()
    {
        var interactions = new List<RawInteraction>
        {
            Make("u1", "search", null),  // search não tem eventId → fora da matriz
        };

        var agg = FeatureBuilderStage.AggregateWeights(interactions, DefaultWeights());

        agg.Should().BeEmpty();
    }

    [Fact]
    public void Split_UserWithOneItem_GoesAllToTrain()
    {
        var cells = new List<FeatureCell>
        {
            new("u1", "A", 1.0),
        };
        var (train, test) = FeatureBuilderStage.Split(cells, 0.3, 42);

        train.Should().HaveCount(1);
        test.Should().BeEmpty();
    }

    [Fact]
    public void Split_ProporcaoRoughlyRespeitada_AndReprodutivel()
    {
        // 10 items for the same user, testRatio=0.3 → ~3 in test, 7 in train
        var cells = Enumerable.Range(0, 10)
            .Select(i => new FeatureCell("u1", $"item_{i}", 1.0))
            .ToList();

        var (train1, test1) = FeatureBuilderStage.Split(cells, 0.3, 42);
        var (train2, test2) = FeatureBuilderStage.Split(cells, 0.3, 42);

        test1.Should().HaveCount(3);
        train1.Should().HaveCount(7);
        // Mesmo seed → mesmo split (RNF05 — reprodutibilidade).
        test1.Select(c => c.ItemId).Should().Equal(test2.Select(c => c.ItemId));
    }

    [Fact]
    public async Task ExecuteAsync_FillsFeatureMatrixWithStats()
    {
        var interactions = new List<RawInteraction>
        {
            Make("u1", "view", "A"),
            Make("u1", "view", "B"),
            Make("u2", "view", "A"),
            Make("u2", "view", "B"),
            Make("u3", "view", "A"),
        };
        var context = new PipelineContext
        {
            RunId = "test",
            Logger = NullLogger.Instance,
            Interactions = interactions
        };
        var stage = new FeatureBuilderStage(Options.Create(new PipelineOptions()));

        await stage.ExecuteAsync(context, CancellationToken.None);

        context.FeatureMatrix.Should().NotBeNull();
        context.FeatureMatrix!.UserCount.Should().Be(3);
        context.FeatureMatrix.ItemCount.Should().Be(2);
        // Sparsity: 3×2 = 6 possible cells, 5 filled → 1 - 5/6 ≈ 0.1667
        context.FeatureMatrix.Sparsity.Should().BeApproximately(1.0 / 6.0, 1e-6);
    }
}
