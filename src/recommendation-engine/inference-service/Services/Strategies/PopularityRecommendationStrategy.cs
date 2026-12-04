using InferenceService.Models;
using InferenceService.Repositories;

namespace InferenceService.Services.Strategies;

/// <summary>
/// Strategy concreta de fallback: recomendações globais por popularidade (doc "__popular__").
/// Independe do usuário — é o caminho de cold-start quando não há documento personalizado.
/// </summary>
public sealed class PopularityRecommendationStrategy : IRecommendationStrategy
{
    private readonly IRecommendationsRepository _repository;

    public PopularityRecommendationStrategy(IRecommendationsRepository repository)
    {
        _repository = repository;
    }

    public string Name => "popularity";

    public Task<UserRecommendations?> ResolveAsync(string userId, CancellationToken cancellationToken) =>
        _repository.GetPopularAsync(cancellationToken);
}
