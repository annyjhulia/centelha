using InferenceService.Repositories;

namespace InferenceService.Services.Strategies;

/// <summary>
/// Fábrica autoral de estratégias de recomendação. Instancia as estratégias concretas a partir
/// do repositório e as devolve na ordem de prioridade — adicionar uma nova estratégia (ex.:
/// recomendação baseada em conteúdo) é incluir uma linha aqui, sem tocar no contexto.
/// </summary>
public sealed class RecommendationStrategyFactory : IRecommendationStrategyFactory
{
    private readonly IRecommendationsRepository _repository;

    public RecommendationStrategyFactory(IRecommendationsRepository repository)
    {
        _repository = repository;
    }

    public IReadOnlyList<IRecommendationStrategy> CreateResolutionChain() =>
    [
        new PersonalizedRecommendationStrategy(_repository),
        new PopularityRecommendationStrategy(_repository),
    ];
}
