using InferenceService.Models;
using InferenceService.Repositories;

namespace InferenceService.Services.Strategies;

/// <summary>
/// Strategy concreta: recomendações personalizadas pré-computadas do usuário (path 3 da
/// Arquitetura §6). Resolve o documento do próprio usuário; retorna <c>null</c> quando ele
/// ainda não tem recomendações (cold-start), cedendo a vez à próxima estratégia da cadeia.
/// </summary>
public sealed class PersonalizedRecommendationStrategy : IRecommendationStrategy
{
    private readonly IRecommendationsRepository _repository;

    public PersonalizedRecommendationStrategy(IRecommendationsRepository repository)
    {
        _repository = repository;
    }

    public string Name => "personalized";

    public Task<UserRecommendations?> ResolveAsync(string userId, CancellationToken cancellationToken) =>
        _repository.GetByUserIdAsync(userId, cancellationToken);
}
