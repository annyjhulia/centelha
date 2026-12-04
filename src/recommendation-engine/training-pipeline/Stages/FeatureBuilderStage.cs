using Microsoft.Extensions.Options;
using TrainingPipeline.Configurations;
using TrainingPipeline.Models;

namespace TrainingPipeline.Stages;

/// <summary>
/// 02 — converts the raw events into a user×item implicit-feedback matrix.
///
/// Weights per type (Architecture §3):
///   view=1, click=2, dwell=DwellBase + min(log1p(dur/1000), DwellLogCap),
///   favorite=4, buyLink=5. search and unknown types are ignored (they do not become
///   matrix cells).
///
/// Aggregation per (user, item) pair: sums the weights, applies log1p to dampen
/// repetitions and fight the ~99.4% sparsity. Deterministic 70/30 split by
/// RandomSeed for reproducibility — the same dataset yields the same holdout.
/// </summary>
public sealed class FeatureBuilderStage : IPipelineStage
{
    public string Name => "02-FeatureBuilder";

    private readonly PipelineOptions _options;

    public FeatureBuilderStage(IOptions<PipelineOptions> options)
    {
        _options = options.Value;
    }

    public Task ExecuteAsync(PipelineContext context, CancellationToken cancellationToken)
    {
        var interactions = context.Interactions
            ?? throw new InvalidOperationException($"{Name} exige Interactions populado.");

        var aggregated = AggregateWeights(interactions, _options.Weights);
        var cells = aggregated
            .Select(kv => new FeatureCell(kv.Key.UserId, kv.Key.ItemId, Math.Log(1 + kv.Value)))
            .ToList();

        var (train, test) = Split(cells, _options.TestSplitRatio, _options.RandomSeed);

        var userCount = cells.Select(c => c.UserId).Distinct().Count();
        var itemCount = cells.Select(c => c.ItemId).Distinct().Count();
        var sparsity = userCount == 0 || itemCount == 0
            ? 1.0
            : 1.0 - (double)cells.Count / ((long)userCount * itemCount);

        context.FeatureMatrix = new FeatureMatrix
        {
            Train = train,
            Test = test,
            UserCount = userCount,
            ItemCount = itemCount,
            Sparsity = sparsity
        };

        context.Logger.LogInformation(
            "[{Stage}] cells={Cells} users={Users} items={Items} sparsity={Sparsity:F4} train={Train} test={Test}",
            Name, cells.Count, userCount, itemCount, sparsity, train.Count, test.Count);

        return Task.CompletedTask;
    }

    /// <summary>
    /// Sums the weight of each event per (user, item) pair. Events without eventId (e.g. search)
    /// do not generate a cell — there is no item↔item link.
    /// </summary>
    internal static Dictionary<(string UserId, string ItemId), double> AggregateWeights(
        IReadOnlyList<RawInteraction> interactions, WeightOptions weights)
    {
        var acc = new Dictionary<(string, string), double>();
        foreach (var i in interactions)
        {
            if (string.IsNullOrWhiteSpace(i.EventId)) continue;
            var w = WeightFor(i, weights);
            if (w <= 0) continue;

            var key = (i.UserId, i.EventId);
            acc[key] = acc.GetValueOrDefault(key) + w;
        }
        return acc;
    }

    /// <summary>Maps the event type to its weight. Returns 0 for non-modeled types.</summary>
    internal static double WeightFor(RawInteraction i, WeightOptions w) => i.Type switch
    {
        "view" => w.View,
        "click" => w.Click,
        "favorite" => w.Favorite,
        "buyLink" => w.BuyLink,
        "dwell" => DwellWeight(i.DurationMs ?? 0, w),
        _ => 0
    };

    private static double DwellWeight(long durationMs, WeightOptions w)
    {
        if (durationMs <= 0) return 0;
        var seconds = durationMs / 1000.0;
        return w.DwellBase + Math.Min(Math.Log(1 + seconds), w.DwellLogCap);
    }

    /// <summary>
    /// Deterministic user-stratified split: each user has ~70/30 of their items between
    /// train and test (instead of shuffling globally, which could empty users from the
    /// holdout). Uses a seed-fixed Random for reproducibility.
    /// </summary>
    internal static (IReadOnlyList<FeatureCell> Train, IReadOnlyList<FeatureCell> Test) Split(
        IReadOnlyList<FeatureCell> cells, double testRatio, int seed)
    {
        var rng = new Random(seed);
        var train = new List<FeatureCell>();
        var test = new List<FeatureCell>();

        foreach (var group in cells.GroupBy(c => c.UserId))
        {
            // Items of the same user in a controlled random order.
            var shuffled = group.OrderBy(_ => rng.Next()).ToList();

            // Users with 1 item: everything goes to training (cannot evaluate a holdout).
            if (shuffled.Count <= 1)
            {
                train.AddRange(shuffled);
                continue;
            }

            var testSize = Math.Max(1, (int)Math.Round(shuffled.Count * testRatio));
            testSize = Math.Min(testSize, shuffled.Count - 1);

            test.AddRange(shuffled.Take(testSize));
            train.AddRange(shuffled.Skip(testSize));
        }

        return (train, test);
    }
}
