using InferenceService.Models;
using InferenceService.Services.Strategies;

namespace InferenceService.Services;

/// <summary>
/// Contexto do padrão Strategy (Architecture §6, path 3 — O(1) read). Não conhece QUAL
/// algoritmo resolve as recomendações: percorre a cadeia de <see cref="IRecommendationStrategy"/>
/// produzida pela <see cref="IRecommendationStrategyFactory"/> e usa a primeira que retornar um
/// documento. Hoje a cadeia é personalizada → popularidade (fallback de cold-start). Se nenhuma
/// estratégia resolve (ex.: pipeline ainda não rodou), devolve lista vazia com estratégia
/// "popularity" para o app renderizar o empty state de forma uniforme.
/// </summary>
public sealed class RecommendationService : IRecommendationService
{
    private const int MaxTop = 50;
    private readonly IRecommendationStrategyFactory _strategyFactory;

    public RecommendationService(IRecommendationStrategyFactory strategyFactory)
    {
        _strategyFactory = strategyFactory;
    }

    public async Task<RecommendationsResponse> RecommendAsync(
        string userId, int top, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(userId))
            throw new ArgumentException("userId is required.", nameof(userId));
        if (top <= 0)
            throw new ArgumentOutOfRangeException(nameof(top), "top deve ser maior que zero.");
        if (top > MaxTop)
            throw new ArgumentOutOfRangeException(nameof(top), $"top cannot exceed {MaxTop}.");

        foreach (var strategy in _strategyFactory.CreateResolutionChain())
        {
            var doc = await strategy.ResolveAsync(userId, cancellationToken);
            if (doc is null)
                continue;

            var items = doc.Items
                .OrderBy(i => i.Rank)
                .Take(top)
                .Select(i => new Recommendation(i.ItemId, i.Score, i.Rank))
                .ToList();

            return new RecommendationsResponse(userId, doc.Strategy, items.Count, items);
        }

        return new RecommendationsResponse(userId, "popularity", 0, []);
    }
}
