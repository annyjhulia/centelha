using FluentAssertions;
using InferenceService.Models;
using InferenceService.Repositories;
using InferenceService.Services;
using InferenceService.Services.Strategies;
using Moq;
using Xunit;

namespace InferenceService.Tests.Services;

public class RecommendationServiceTests
{
    private readonly Mock<IRecommendationsRepository> _repoMock = new();
    private readonly RecommendationService _sut;

    public RecommendationServiceTests()
    {
        // Context recebe a factory autoral, que produz a cadeia de estratégias sobre o repositório.
        _sut = new RecommendationService(new RecommendationStrategyFactory(_repoMock.Object));
    }

    private static UserRecommendations MakeDoc(string id, string strategy, params (string ItemId, double Score, int Rank)[] items) =>
        new(id, strategy, "run_test", items.Select(x => new RecommendationItem(x.ItemId, x.Score, x.Rank)).ToList(), DateTime.UtcNow);

    [Fact]
    public async Task RecommendAsync_UserWithDocument_ReturnsItemBased()
    {
        var doc = MakeDoc("u_42", "item-based",
            ("show_b", 0.9, 1), ("show_c", 0.8, 2), ("show_d", 0.7, 3));
        _repoMock.Setup(r => r.GetByUserIdAsync("u_42", It.IsAny<CancellationToken>())).ReturnsAsync(doc);

        var result = await _sut.RecommendAsync("u_42", 10, CancellationToken.None);

        result.Strategy.Should().Be("item-based");
        result.UserId.Should().Be("u_42");
        result.Items.Should().HaveCount(3);
        result.Count.Should().Be(3);
        result.Items[0].ItemId.Should().Be("show_b");
    }

    [Fact]
    public async Task RecommendAsync_RespectsTopParameter()
    {
        var doc = MakeDoc("u_42", "item-based",
            ("a", 0.9, 1), ("b", 0.8, 2), ("c", 0.7, 3), ("d", 0.6, 4));
        _repoMock.Setup(r => r.GetByUserIdAsync("u_42", It.IsAny<CancellationToken>())).ReturnsAsync(doc);

        var result = await _sut.RecommendAsync("u_42", 2, CancellationToken.None);

        result.Items.Should().HaveCount(2);
        result.Items.Select(i => i.Rank).Should().Equal(1, 2);
    }

    [Fact]
    public async Task RecommendAsync_WithoutDocument_FallsBackToGlobalPopular()
    {
        // GetByUserIdAsync default (= null), GetPopular retorna doc populado.
        var popular = MakeDoc("__popular__", "popularity",
            ("show_top1", 1000, 1), ("show_top2", 800, 2));
        _repoMock.Setup(r => r.GetPopularAsync(It.IsAny<CancellationToken>())).ReturnsAsync(popular);

        var result = await _sut.RecommendAsync("u_unknown", 5, CancellationToken.None);

        result.Strategy.Should().Be("popularity");
        result.Items.Should().HaveCount(2);
        _repoMock.Verify(r => r.GetByUserIdAsync("u_unknown", It.IsAny<CancellationToken>()), Times.Once);
        _repoMock.Verify(r => r.GetPopularAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task RecommendAsync_WithoutDocumentAndWithoutPopular_ReturnsEmptyList()
    {
        // Possible case before the first pipeline run.
        var result = await _sut.RecommendAsync("u_unknown", 5, CancellationToken.None);

        result.Strategy.Should().Be("popularity");
        result.Items.Should().BeEmpty();
        result.Count.Should().Be(0);
    }

    [Fact]
    public async Task RecommendAsync_OrdersByRank()
    {
        // Out-of-order document in the database — the service must return it in rank ASC.
        var doc = MakeDoc("u_42", "item-based",
            ("third", 0.5, 3), ("first", 0.9, 1), ("second", 0.7, 2));
        _repoMock.Setup(r => r.GetByUserIdAsync("u_42", It.IsAny<CancellationToken>())).ReturnsAsync(doc);

        var result = await _sut.RecommendAsync("u_42", 10, CancellationToken.None);

        result.Items.Select(i => i.ItemId).Should().Equal("first", "second", "third");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task RecommendAsync_EmptyUserId_ThrowsArgumentException(string? userId)
    {
        var act = async () => await _sut.RecommendAsync(userId!, 10, CancellationToken.None);
        await act.Should().ThrowAsync<ArgumentException>();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public async Task RecommendAsync_InvalidTop_ThrowsArgumentOutOfRange(int invalidTop)
    {
        var act = async () => await _sut.RecommendAsync("u_42", invalidTop, CancellationToken.None);
        await act.Should().ThrowAsync<ArgumentOutOfRangeException>();
    }

    [Fact]
    public async Task RecommendAsync_TopAboveLimit_ThrowsArgumentOutOfRange()
    {
        var act = async () => await _sut.RecommendAsync("u_42", 51, CancellationToken.None);
        await act.Should().ThrowAsync<ArgumentOutOfRangeException>().WithMessage("*50*");
    }
}
