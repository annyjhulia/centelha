using FluentAssertions;
using InferenceService.Models;
using InferenceService.Repositories;
using InferenceService.Services.Strategies;
using Moq;
using Xunit;

namespace InferenceService.Tests.Services;

/// <summary>
/// Cobre o padrão Strategy + Factory do inference-service: cada estratégia concreta e a ordem
/// da cadeia produzida pela fábrica.
/// </summary>
public class RecommendationStrategyTests
{
    private readonly Mock<IRecommendationsRepository> _repoMock = new();

    private static UserRecommendations MakeDoc(string id, string strategy) =>
        new(id, strategy, "run_test", [new RecommendationItem("show_a", 0.9, 1)], DateTime.UtcNow);

    [Fact]
    public async Task PersonalizedStrategy_ResolvesUserDocument()
    {
        var doc = MakeDoc("u_42", "item-based");
        _repoMock.Setup(r => r.GetByUserIdAsync("u_42", It.IsAny<CancellationToken>())).ReturnsAsync(doc);
        var strategy = new PersonalizedRecommendationStrategy(_repoMock.Object);

        var result = await strategy.ResolveAsync("u_42", CancellationToken.None);

        strategy.Name.Should().Be("personalized");
        result.Should().BeSameAs(doc);
        _repoMock.Verify(r => r.GetByUserIdAsync("u_42", It.IsAny<CancellationToken>()), Times.Once);
        _repoMock.Verify(r => r.GetPopularAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task PersonalizedStrategy_ReturnsNull_WhenNoUserDocument()
    {
        var strategy = new PersonalizedRecommendationStrategy(_repoMock.Object);

        var result = await strategy.ResolveAsync("u_unknown", CancellationToken.None);

        result.Should().BeNull();
    }

    [Fact]
    public async Task PopularityStrategy_ResolvesGlobalDocument_IgnoringUser()
    {
        var popular = MakeDoc("__popular__", "popularity");
        _repoMock.Setup(r => r.GetPopularAsync(It.IsAny<CancellationToken>())).ReturnsAsync(popular);
        var strategy = new PopularityRecommendationStrategy(_repoMock.Object);

        var result = await strategy.ResolveAsync("any_user", CancellationToken.None);

        strategy.Name.Should().Be("popularity");
        result.Should().BeSameAs(popular);
        _repoMock.Verify(r => r.GetPopularAsync(It.IsAny<CancellationToken>()), Times.Once);
        _repoMock.Verify(r => r.GetByUserIdAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public void Factory_ProducesChain_PersonalizedThenPopularity()
    {
        var factory = new RecommendationStrategyFactory(_repoMock.Object);

        var chain = factory.CreateResolutionChain();

        chain.Select(s => s.Name).Should().Equal("personalized", "popularity");
        chain[0].Should().BeOfType<PersonalizedRecommendationStrategy>();
        chain[1].Should().BeOfType<PopularityRecommendationStrategy>();
    }
}
