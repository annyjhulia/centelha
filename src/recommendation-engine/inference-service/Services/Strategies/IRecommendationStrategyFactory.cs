namespace InferenceService.Services.Strategies;

/// <summary>
/// Criacional — Factory. Produz a cadeia ordenada de estratégias de recomendação que o
/// contexto deve tentar em sequência. Centraliza a decisão de QUAIS estratégias existem e em
/// QUE ordem são aplicadas, sem que o contexto instancie (<c>new</c>) ou conheça os tipos
/// concretos.
/// </summary>
public interface IRecommendationStrategyFactory
{
    /// <summary>
    /// Cadeia ordenada por prioridade: a primeira estratégia que resolver um documento
    /// não-nulo é a usada. Hoje: personalizada → popularidade (fallback de cold-start).
    /// </summary>
    IReadOnlyList<IRecommendationStrategy> CreateResolutionChain();
}
