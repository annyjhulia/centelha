using FluentAssertions;
using TrainingPipeline.Stages;
using Xunit;

namespace TrainingPipeline.Tests.Stages;

public class RecommenderTests
{
    /// <summary>Same topology as the synthetic dataset used in the inference-service:
    /// A, B, C, D share users (similarity > 0); Z is isolated.</summary>
    private static Dictionary<string, Dictionary<string, double>> SampleItemVectors() => new()
    {
        ["A"] = new() { ["u1"] = 1.0, ["u2"] = 1.0, ["u3"] = 1.0 },
        ["B"] = new() { ["u1"] = 1.0, ["u2"] = 1.0 },
        ["C"] = new() { ["u1"] = 1.0 },
        ["D"] = new() { ["u2"] = 1.0 },
        ["Z"] = new() { ["u4"] = 1.0 },
    };

    [Fact]
    public void CosineSimilarity_IdenticalVectors_ReturnsOne()
    {
        var a = new Dictionary<string, double> { ["u1"] = 1.0, ["u2"] = 1.0 };
        Recommender.CosineSimilarity(a, a).Should().BeApproximately(1.0, 1e-10);
    }

    [Fact]
    public void CosineSimilarity_OrthogonalVectors_ReturnsZero()
    {
        var a = new Dictionary<string, double> { ["u1"] = 1.0 };
        var b = new Dictionary<string, double> { ["u2"] = 1.0 };
        Recommender.CosineSimilarity(a, b).Should().Be(0);
    }

    [Fact]
    public void CosineSimilarity_EmptyVector_ReturnsZero()
    {
        var empty = new Dictionary<string, double>();
        var v = new Dictionary<string, double> { ["u1"] = 1 };
        Recommender.CosineSimilarity(empty, v).Should().Be(0);
    }

    [Fact]
    public void RecommendForUser_DoesNotIncludeAlreadyConsumedItems()
    {
        var consumed = new Dictionary<string, double> { ["A"] = 1.0 };
        var recs = Recommender.RecommendForUser(SampleItemVectors(), consumed, topN: 10, k: 20);

        recs.Select(r => r.ItemId).Should().NotContain("A");
    }

    [Fact]
    public void RecommendForUser_OrdersByScoreAndAssignsSequentialRank()
    {
        var consumed = new Dictionary<string, double> { ["A"] = 1.0 };
        var recs = Recommender.RecommendForUser(SampleItemVectors(), consumed, topN: 10, k: 20);

        recs.Select(r => r.Score).Should().BeInDescendingOrder();
        recs.Select(r => r.Rank).Should().Equal(Enumerable.Range(1, recs.Count));
    }

    [Fact]
    public void RecommendForUser_ItemMaisSimilarFicaEmPrimeiro()
    {
        // User consome A. B co-ocorre com A em 2 users; C e D em 1.
        // Cosseno(A,B) > Cosseno(A,C) = Cosseno(A,D) — B vai pra frente.
        var consumed = new Dictionary<string, double> { ["A"] = 1.0 };
        var recs = Recommender.RecommendForUser(SampleItemVectors(), consumed, topN: 10, k: 20);

        recs.First().ItemId.Should().Be("B");
    }

    [Fact]
    public void RecommendForUser_RespeitaTopN()
    {
        var consumed = new Dictionary<string, double> { ["A"] = 1.0 };
        var recs = Recommender.RecommendForUser(SampleItemVectors(), consumed, topN: 1, k: 20);

        recs.Should().HaveCount(1);
    }

    [Fact]
    public void RecommendForUser_ItemWithoutNeighbors_ReturnsEmptyList()
    {
        // Z shares users with no one — no similarity > 0.
        var consumed = new Dictionary<string, double> { ["Z"] = 1.0 };
        var recs = Recommender.RecommendForUser(SampleItemVectors(), consumed, topN: 10, k: 20);

        recs.Should().BeEmpty();
    }

    [Fact]
    public void Popularity_OrdersByCardinality()
    {
        var recs = Recommender.Popularity(SampleItemVectors(), new HashSet<string>(), topN: 10);

        recs.First().ItemId.Should().Be("A");  // 3 users
        recs.Select(r => r.Rank).Should().Equal(Enumerable.Range(1, recs.Count));
    }

    [Fact]
    public void Popularity_ExcludesAlreadyConsumedItems()
    {
        var consumed = new HashSet<string> { "A" };
        var recs = Recommender.Popularity(SampleItemVectors(), consumed, topN: 10);
        recs.Select(r => r.ItemId).Should().NotContain("A");
    }
}
