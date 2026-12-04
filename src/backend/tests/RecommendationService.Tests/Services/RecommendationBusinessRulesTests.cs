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

/// <summary>
/// Testes de regras de negócio do fluxo de recomendação (#284), com cenários positivos e
/// negativos explícitos. Documentam o contrato de comportamento que a API expõe ao portal:
/// quando há histórico, a lista personalizada é devolvida; em cold-start (sem recomendações)
/// a resposta é vazia e não há resolução de venues; a estratégia de fallback (popularity) é
/// surfada ao cliente; e o N solicitado é repassado ao inference-service.
/// Determinísticos e sem rede: o inference-service e o venue locator são dublês (Moq).
/// </summary>
public class RecommendationBusinessRulesTests
{
    private readonly Mock<IInferenceClient> _inference = new();
    private readonly Mock<IVenueLocator> _venues = new();
    private readonly RecommendationOrchestrator _sut;
    private readonly GeoOptions _geoOptions = new() { ProximityWeight = 0.5, MaxConsideredDistanceKm = 100 };

    public RecommendationBusinessRulesTests()
    {
        var reRanker = new GeoReRanker(new HaversineDistanceCalculator(), Options.Create(_geoOptions));
        _sut = new RecommendationOrchestrator(
            _inference.Object, _venues.Object, reRanker,
            Options.Create(_geoOptions), NullLogger<RecommendationOrchestrator>.Instance);
    }

    private void SetupInference(string strategy, params InferenceRecommendation[] items) =>
        _inference
            .Setup(c => c.GetRecommendationsAsync(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new InferenceResponse("u_1", strategy, items.Length, items.ToList()));

    // ---------------- Cenário POSITIVO: usuário com histórico ----------------

    [Fact]
    public async Task GetAsync_WarmUser_ReturnsPersonalizedListInInferenceOrder()
    {
        // Regra: com histórico, a API devolve a lista item-based na ordem de relevância do modelo
        // (sem geo, a ordem do inference é preservada).
        SetupInference("item-based",
            new InferenceRecommendation("show_a", 0.95, 1),
            new InferenceRecommendation("show_b", 0.80, 2),
            new InferenceRecommendation("show_c", 0.65, 3));

        var result = await _sut.GetAsync("u_1", 3, userLocation: null, proximityWeight: null, CancellationToken.None);

        result.Strategy.Should().Be("item-based");
        result.Count.Should().Be(3);
        result.GeoApplied.Should().BeFalse();
        result.Items.Select(i => i.ItemId).Should().ContainInOrder("show_a", "show_b", "show_c");
    }

    // ---------------- Cenário NEGATIVO: cold-start sem recomendações ----------------

    [Fact]
    public async Task GetAsync_ColdStartWithNoRecommendations_ReturnsEmpty_AndSkipsVenueResolution()
    {
        // Regra: usuário sem recomendações disponíveis → resposta vazia, geo não aplicado e
        // NENHUMA chamada de resolução de venues (evita custo/latência à toa), mesmo com
        // localização e peso de proximidade informados.
        SetupInference("item-based" /* nenhum item */);

        var result = await _sut.GetAsync(
            "u_1", 10, userLocation: new Coordinates(-23.5, -46.6), proximityWeight: 0.7, CancellationToken.None);

        result.Count.Should().Be(0);
        result.Items.Should().BeEmpty();
        result.GeoApplied.Should().BeFalse();
        _venues.Verify(v => v.ResolveAsync(It.IsAny<IReadOnlyList<string>>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    // ---------------- Cenário NEGATIVO/Fallback: estratégia popularity é surfada ----------------

    [Fact]
    public async Task GetAsync_PopularityFallback_IsSurfacedToClient()
    {
        // Regra: quando o modelo cai no fallback de popularidade (cold-start), a API deve
        // expor Strategy="popularity" para que a camada de UX saiba que não é personalizado.
        SetupInference("popularity",
            new InferenceRecommendation("top_1", 0.99, 1),
            new InferenceRecommendation("top_2", 0.98, 2));

        var result = await _sut.GetAsync("u_new", 2, userLocation: null, proximityWeight: null, CancellationToken.None);

        result.Strategy.Should().Be("popularity");
        result.Items.Should().HaveCount(2);
    }

    // ---------------- Regra de contrato: N solicitado é repassado ao inference ----------------

    [Theory]
    [InlineData(5)]
    [InlineData(20)]
    public async Task GetAsync_ForwardsRequestedTopToInference(int top)
    {
        SetupInference("item-based", new InferenceRecommendation("x", 0.5, 1));

        await _sut.GetAsync("u_1", top, userLocation: null, proximityWeight: null, CancellationToken.None);

        _inference.Verify(
            c => c.GetRecommendationsAsync("u_1", top, It.IsAny<CancellationToken>()), Times.Once);
    }
}
