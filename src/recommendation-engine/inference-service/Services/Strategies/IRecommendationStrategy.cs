using InferenceService.Models;

namespace InferenceService.Services.Strategies;

/// <summary>
/// Comportamental — Strategy. Cada estratégia concreta sabe resolver o documento-fonte de
/// recomendações de um usuário (personalizado, popularidade, etc.). O contexto
/// (<see cref="RecommendationService"/>) seleciona entre elas polimorficamente, sem conhecer
/// o tipo concreto — o cerne do padrão Strategy.
/// </summary>
public interface IRecommendationStrategy
{
    /// <summary>Nome estável da estratégia, usado para ordenação da cadeia e observabilidade.</summary>
    string Name { get; }

    /// <summary>
    /// Resolve o documento de recomendações para o usuário, ou <c>null</c> quando esta
    /// estratégia não tem nada a oferecer (deixando o contexto seguir para a próxima).
    /// </summary>
    Task<UserRecommendations?> ResolveAsync(string userId, CancellationToken cancellationToken);
}
