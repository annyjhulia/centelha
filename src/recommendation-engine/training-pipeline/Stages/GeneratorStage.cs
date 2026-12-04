using Microsoft.Extensions.Options;
using TrainingPipeline.Configurations;
using TrainingPipeline.Models;

namespace TrainingPipeline.Stages;

/// <summary>
/// 05 — produces the final top-N that will be written to "recommendations".
///   - For each user with history: item-based top-N (same computation as the Validator).
///   - Global popularity list ("__popular__"): cold-start for new users.
/// </summary>
public sealed class GeneratorStage : IPipelineStage
{
    public string Name => "05-Generator";

    private readonly PipelineOptions _options;

    public GeneratorStage(IOptions<PipelineOptions> options)
    {
        _options = options.Value;
    }

    public Task ExecuteAsync(PipelineContext context, CancellationToken cancellationToken)
    {
        var model = context.Model
            ?? throw new InvalidOperationException($"{Name} exige Model.");

        var byUser = new List<GeneratedUserRecommendations>(model.UserConsumption.Count);
        foreach (var (userId, consumed) in model.UserConsumption)
        {
            var top = Recommender.RecommendForUser(model.ItemVectors, consumed, _options.TopN, _options.K);

            // User without neighborhood → receives popularity (individual cold-start).
            if (top.Count == 0)
            {
                top = Recommender.Popularity(model.ItemVectors, new HashSet<string>(consumed.Keys), _options.TopN);
                if (top.Count > 0)
                    byUser.Add(new GeneratedUserRecommendations(userId, "popularity", top));
            }
            else
            {
                byUser.Add(new GeneratedUserRecommendations(userId, "item-based", top));
            }
        }

        var popular = Recommender.Popularity(model.ItemVectors, new HashSet<string>(), _options.TopN);

        context.Recommendations = new GeneratedRecommendations
        {
            ByUser = byUser,
            Popular = popular
        };

        context.Logger.LogInformation(
            "[{Stage}] users={Users} popular={Pop}", Name, byUser.Count, popular.Count);

        return Task.CompletedTask;
    }
}
