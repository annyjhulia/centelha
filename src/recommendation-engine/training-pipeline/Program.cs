using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using TrainingPipeline.Clients;
using TrainingPipeline.Configurations;
using TrainingPipeline.Models;
using TrainingPipeline.Seed;
using TrainingPipeline.Stages;

// optional .env (same convention as the database-api).
DotNetEnv.Env.TraversePath().Load();

var builder = Host.CreateApplicationBuilder(args);

builder.Services.Configure<PipelineOptions>(builder.Configuration.GetSection("Pipeline"));

var databaseApiUrl = builder.Configuration["Services:DatabaseApiUrl"]
    ?? Environment.GetEnvironmentVariable("DATABASE_API_URL")
    ?? "http://localhost:5005";

builder.Services.AddHttpClient<IDatabaseApiClient, DatabaseApiClient>(c =>
{
    c.BaseAddress = new Uri(databaseApiUrl.TrimEnd('/') + "/");
    c.Timeout = TimeSpan.FromMinutes(10);  // bulk uploads do seed podem demorar
});

builder.Services.AddTransient<IngestStage>();
builder.Services.AddTransient<FeatureBuilderStage>();
builder.Services.AddTransient<TrainerStage>();
builder.Services.AddTransient<ValidatorStage>();
builder.Services.AddTransient<GeneratorStage>();
builder.Services.AddTransient<PublisherStage>();
builder.Services.AddTransient<CsvSeeder>();

using var host = builder.Build();

var logger = host.Services.GetRequiredService<ILoggerFactory>().CreateLogger("Pipeline");
var mode = ParseMode(args);

try
{
    switch (mode)
    {
        case RunMode.Seed:
            await RunSeedAsync(host, logger, args);
            break;
        case RunMode.Train:
            await RunTrainingAsync(host, logger);
            break;
    }
}
catch (Exception ex)
{
    logger.LogError(ex, "Pipeline falhou.");
    Environment.ExitCode = 1;
}

return;

static RunMode ParseMode(string[] args)
{
    if (args.Length > 0 && args[0].Equals("--seed", StringComparison.OrdinalIgnoreCase))
        return RunMode.Seed;
    return RunMode.Train;
}

static async Task RunSeedAsync(IHost host, ILogger logger, string[] args)
{
    var path = args.Length > 1
        ? args[1]
        : Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "..", "dataset", "dataset_recomendacao.csv");
    path = Path.GetFullPath(path);

    var seeder = host.Services.GetRequiredService<CsvSeeder>();
    logger.LogInformation("Seed: lendo CSV de {Path}", path);
    var inserted = await seeder.SeedAsync(path, CancellationToken.None);
    logger.LogInformation("Seed finished: {Inserted} interactions inserted.", inserted);
}

static async Task RunTrainingAsync(IHost host, ILogger logger)
{
    var context = new PipelineContext
    {
        RunId = $"run_{DateTime.UtcNow:yyyy-MM-dd_HHmmss}",
        Logger = logger
    };

    logger.LogInformation("Iniciando run {RunId}", context.RunId);

    var stages = new IPipelineStage[]
    {
        host.Services.GetRequiredService<IngestStage>(),
        host.Services.GetRequiredService<FeatureBuilderStage>(),
        host.Services.GetRequiredService<TrainerStage>(),
        host.Services.GetRequiredService<ValidatorStage>(),
        host.Services.GetRequiredService<GeneratorStage>(),
        host.Services.GetRequiredService<PublisherStage>()
    };

    foreach (var stage in stages)
    {
        logger.LogInformation("→ {Stage}", stage.Name);
        await stage.ExecuteAsync(context, CancellationToken.None);
    }

    logger.LogInformation("Run {RunId} finalizado.", context.RunId);
}

internal enum RunMode { Train, Seed }

// Accessible to the test project.
public partial class Program { }
