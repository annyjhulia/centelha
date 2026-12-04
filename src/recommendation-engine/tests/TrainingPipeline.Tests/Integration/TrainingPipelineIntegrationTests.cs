using System.Text.Json;
using FluentAssertions;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Driver;
using Testcontainers.MongoDb;
using TrainingPipeline.Clients;
using TrainingPipeline.Configurations;
using TrainingPipeline.Models;
using TrainingPipeline.Stages;
using WireMock.RequestBuilders;
using WireMock.ResponseBuilders;
using WireMock.Server;
using Xunit;

namespace TrainingPipeline.Tests.Integration;

/// <summary>
/// Integration test of the training-pipeline with the two dependencies isolated:
///
///   • OWNED dependency — MongoDB ("interactions" collection) via Testcontainers.
///     It is the dataset system of record: the cassette is written to Mongo and re-read
///     from there, validating the BSON contract (StoredInteraction). The Database API exposes
///     exactly that persisted dataset — that is why Mongo is the source of truth of the
///     test, and not a decorative round-trip.
///
///   • CONSUMED dependency — Database API via WireMock.Net. The pipeline does NOT access
///     Mongo diretamente; ele consome GET /interactions, POST /recommendations/bulk e
///     POST /model-metrics por HTTP. O WireMock devolve o dataset relido do Mongo.
///
/// The "VCR cassette" here is a curated, deterministic JSON fixture (replay), not a
/// recording of real traffic — a deliberate choice to keep the test reproducible.
/// </summary>
public sealed class TrainingPipelineIntegrationTests : IAsyncLifetime
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    private readonly MongoDbContainer _mongoDb = new MongoDbBuilder("mongo:7.0")
        .Build();

    public async Task InitializeAsync() => await _mongoDb.StartAsync();

    public async Task DisposeAsync() => await _mongoDb.DisposeAsync();

    [Fact]
    public async Task ExecuteAsync_FullFlow_WithApprovedModel_PublishesRecommendationsAndMetrics()
    {
        var interactions = await LoadCassetteIntoMongoAsync();
        var server = WireMockServer.Start();

        try
        {
            StubDatabaseApi(server, interactions);

            var context = await ExecuteFullPipelineAsync(
                server,
                BuildOptions(forceGateFailure: false),
                runId: "run_training_pipeline_success");

            context.Interactions.Should().HaveCount(interactions.Count);
            context.FeatureMatrix.Should().NotBeNull();
            context.Model.Should().NotBeNull();
            context.Validation!.GatePassed.Should().BeTrue();
            context.Recommendations!.ByUser.Should().NotBeEmpty();
            context.Recommendations.Popular.Should().NotBeEmpty();

            CountGetRequestsTo(server, "/interactions").Should().Be(1);
            CountPostRequestsTo(server, "/recommendations/bulk").Should().Be(1);
            CountPostRequestsTo(server, "/model-metrics").Should().Be(1);
        }
        finally
        {
            server.Stop();
        }
    }

    [Fact]
    public async Task ExecuteAsync_FullFlow_WithRejectedQualityGate_DoesNotOverwriteRecommendations()
    {
        var interactions = await LoadCassetteIntoMongoAsync();
        var server = WireMockServer.Start();

        try
        {
            StubDatabaseApi(server, interactions);

            var context = await ExecuteFullPipelineAsync(
                server,
                BuildOptions(forceGateFailure: true),
                runId: "run_training_pipeline_rejected");

            context.Validation!.GatePassed.Should().BeFalse();
            context.Validation.GateFailures.Should().NotBeEmpty();
            context.Recommendations!.ByUser.Should().NotBeEmpty();

            CountGetRequestsTo(server, "/interactions").Should().Be(1);
            CountPostRequestsTo(server, "/recommendations/bulk").Should().Be(0);
            CountPostRequestsTo(server, "/model-metrics").Should().Be(1);
        }
        finally
        {
            server.Stop();
        }
    }

    private async Task<IReadOnlyList<RawInteraction>> LoadCassetteIntoMongoAsync()
    {
        var interactions = ReadVcrCassette();
        var collection = GetInteractionsCollection();

        await collection.DeleteManyAsync(Builders<StoredInteraction>.Filter.Empty);
        await collection.InsertManyAsync(interactions.Select(StoredInteraction.FromRaw));

        var stored = await collection
            .Find(Builders<StoredInteraction>.Filter.Empty)
            .SortBy(i => i.CreatedAt)
            .ToListAsync();

        stored.Should().HaveCount(interactions.Count);
        stored.Select(i => i.EventId).Should().Contain("show_rei_leao");
        stored.Select(i => i.EventId).Should().Contain("show_bibi");

        return stored.Select(i => i.ToRaw()).ToList();
    }

    private IMongoCollection<StoredInteraction> GetInteractionsCollection()
    {
        var client = new MongoClient(_mongoDb.GetConnectionString());
        var database = client.GetDatabase("training_pipeline_tests");
        return database.GetCollection<StoredInteraction>("interactions");
    }

    private static IReadOnlyList<RawInteraction> ReadVcrCassette()
    {
        var path = Path.Combine(
            AppContext.BaseDirectory,
            "Fixtures",
            "Vcr",
            "training-pipeline-interactions.json");

        var json = File.ReadAllText(path);
        return JsonSerializer.Deserialize<List<RawInteraction>>(json, Json)
            ?? throw new InvalidOperationException("VCR de interacoes do training-pipeline vazio.");
    }

    private static void StubDatabaseApi(WireMockServer server, IReadOnlyList<RawInteraction> interactions)
    {
        server
            .Given(Request.Create().WithPath("/interactions").UsingGet())
            .RespondWith(Response.Create()
                .WithStatusCode(200)
                .WithHeader("Content-Type", "application/json")
                .WithBody(JsonSerializer.Serialize(interactions, Json)));

        server
            .Given(Request.Create().WithPath("/recommendations/bulk").UsingPost())
            .RespondWith(Response.Create().WithStatusCode(204));

        server
            .Given(Request.Create().WithPath("/model-metrics").UsingPost())
            .RespondWith(Response.Create().WithStatusCode(201));
    }

    private static async Task<PipelineContext> ExecuteFullPipelineAsync(
        WireMockServer server,
        PipelineOptions options,
        string runId)
    {
        using var httpClient = new HttpClient
        {
            BaseAddress = new Uri(server.Urls[0].TrimEnd('/') + "/")
        };

        var databaseApiClient = new DatabaseApiClient(httpClient);
        var configuredOptions = Options.Create(options);
        var context = new PipelineContext
        {
            RunId = runId,
            Logger = NullLogger.Instance
        };

        IPipelineStage[] stages =
        [
            new IngestStage(databaseApiClient, configuredOptions),
            new FeatureBuilderStage(configuredOptions),
            new TrainerStage(configuredOptions),
            new ValidatorStage(configuredOptions),
            new GeneratorStage(configuredOptions),
            new PublisherStage(databaseApiClient, configuredOptions)
        ];

        foreach (var stage in stages)
            await stage.ExecuteAsync(context, CancellationToken.None);

        return context;
    }

    private static PipelineOptions BuildOptions(bool forceGateFailure) => new()
    {
        TopN = 3,
        K = 20,
        TestSplitRatio = 0.25,
        RandomSeed = 7,
        IngestSinceDays = 3_650,
        IngestLimit = 100,
        QualityGate = forceGateFailure
            ? new QualityGateOptions
            {
                MinRecallAt10 = 1.01,
                MinCoverage = 1.01,
                MaxRecallRegression = 0
            }
            : new QualityGateOptions
            {
                MinRecallAt10 = 0,
                MinCoverage = 0,
                MaxRecallRegression = 1
            },
        Baseline = forceGateFailure
            ? new BaselineOptions { RecallAt10 = 2.0 }
            : new BaselineOptions { RecallAt10 = 0 }
    };

    private static int CountGetRequestsTo(WireMockServer server, string path) =>
        server.FindLogEntries(Request.Create().WithPath(path).UsingGet()).Count();

    private static int CountPostRequestsTo(WireMockServer server, string path) =>
        server.FindLogEntries(Request.Create().WithPath(path).UsingPost()).Count();

    private sealed class StoredInteraction
    {
        [BsonId]
        public ObjectId Id { get; set; }

        [BsonElement("userId")]
        public string UserId { get; set; } = string.Empty;

        [BsonElement("type")]
        public string Type { get; set; } = string.Empty;

        [BsonElement("createdAt")]
        public DateTime CreatedAt { get; set; }

        [BsonElement("eventId")]
        public string? EventId { get; set; }

        [BsonElement("sessionId")]
        public string? SessionId { get; set; }

        [BsonElement("durationMs")]
        public long? DurationMs { get; set; }

        [BsonElement("searchTerm")]
        public string? SearchTerm { get; set; }

        [BsonElement("fromScreen")]
        public string? FromScreen { get; set; }

        [BsonElement("toScreen")]
        public string? ToScreen { get; set; }

        [BsonElement("value")]
        public bool? Value { get; set; }

        public static StoredInteraction FromRaw(RawInteraction raw) => new()
        {
            UserId = raw.UserId,
            Type = raw.Type,
            CreatedAt = raw.CreatedAt,
            EventId = raw.EventId,
            SessionId = raw.SessionId,
            DurationMs = raw.DurationMs,
            SearchTerm = raw.SearchTerm,
            FromScreen = raw.FromScreen,
            ToScreen = raw.ToScreen,
            Value = raw.Value
        };

        public RawInteraction ToRaw() => new(
            UserId,
            Type,
            CreatedAt,
            EventId,
            SessionId,
            DurationMs,
            SearchTerm,
            FromScreen,
            ToScreen,
            Value);
    }
}
