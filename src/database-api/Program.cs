using DatabaseApi.Cache;
using DatabaseApi.Data;
using DatabaseApi.Models;
using DatabaseApi.Repositories;
using MongoDB.Driver;
using Npgsql;

// ============================================================
// STEP 1 — Load .env BEFORE anything else.
// DotNetEnv reads the .env file (starting from the current directory, walking up
// until it finds one) and injects each key as a process environment variable.
// After this, builder.Configuration["MONGO_CONNECTION_STRING"] will work.
// ============================================================
DotNetEnv.Env.TraversePath().Load();

var builder = WebApplication.CreateBuilder(args);

// ============================================================
// STEP 2 — Register PostgreSQL (Supabase) with RAW Npgsql (no ORM).
//
// NpgsqlDataSource is the official connection factory of Npgsql 7+.
// It manages the pool internally, is thread-safe, and must be a SINGLETON
// (like MongoClient). Each query then requests a connection via
// OpenConnectionAsync() and returns it on dispose.
//
// No AppDbContext, no automatic migrations, no LINQ-to-SQL.
// Repositories write SQL by hand using NpgsqlCommand.
// ============================================================
static string? NullIfBlank(string? s) => string.IsNullOrWhiteSpace(s) ? null : s;

// Resolve the Postgres connection string once. It is read from the Configuration,
// which already aggregates environment variables (DotNetEnv injects the .env into
// the process) and test overrides (WebApplicationFactory.UseSetting). This way
// Docker and the integration tests use exactly the same resolution path.
var postgresConn =
    NullIfBlank(builder.Configuration.GetConnectionString("Postgres"))
    ?? NullIfBlank(builder.Configuration["SUPABASE_DB_CONNECTION_STRING"])
    ?? NullIfBlank(builder.Configuration["ConnectionStrings__Postgres"])
    ?? throw new InvalidOperationException(
        "Postgres connection string is not configured. " +
        "Set ConnectionStrings:Postgres or the SUPABASE_DB_CONNECTION_STRING environment variable.");

// Tuning de pool/pooler: o teste de carga (k6) mostrou que o caminho de leitura
// GET /shows saturava sob 50 VUs — o pool padrão abria conexões sem teto efetivo e
// formava fila no pooler do Supabase, gerando timeouts. Fixamos um pool enxuto e
// quente, com timeouts curtos (fail-fast em vez de pendurar 30 s) e keep-alive.
postgresConn = TunePostgresPool(postgresConn);

static string TunePostgresPool(string connectionString) =>
    new NpgsqlConnectionStringBuilder(connectionString)
    {
        MaxPoolSize = 20,             // teto alinhado ao limite do pooler (free tier)
        MinPoolSize = 2,              // conexões já quentes para absorver rajadas
        ConnectionIdleLifetime = 60,  // poda conexões ociosas após 60 s
        ConnectionPruningInterval = 10,
        Timeout = 15,                 // falha ao obter conexão em 15 s (sem pendurar)
        CommandTimeout = 30,
        KeepAlive = 30,               // mantém a conexão viva atrás do pooler
    }.ConnectionString;

// NpgsqlDataSource (singleton) — injected by the HealthController for the health ping.
builder.Services.AddSingleton(_ => NpgsqlDataSource.Create(postgresConn));
// NpgsqlConnectionFactory (IDbConnectionFactory) — injected by the SQL repositories.
builder.Services.AddSingleton<IDbConnectionFactory>(_ => new NpgsqlConnectionFactory(postgresConn));
builder.Services.AddScoped<IShowRepository, ShowRepository>();
builder.Services.AddScoped<IVenueRepository, VenueRepository>();
builder.Services.AddScoped<IUserRecommendationsRepository, UserRecommendationsRepository>();
builder.Services.AddScoped<IModelMetricsRepository, ModelMetricsRepository>();

// ============================================================
// STEP 3 — Register MongoDB.
// IMongoClient is a Singleton (the driver manages the pool internally, thread-safe).
// MongoContext is a Singleton because it only wraps the IMongoClient.
// MongoDB.Driver is NOT an ORM — it is the official driver; the BSON<->POCO mapping
// via [BsonElement] is a natural part of any document database.
// ============================================================
var mongoConn = builder.Configuration["MONGO_CONNECTION_STRING"]
    ?? throw new InvalidOperationException(
        "MONGO_CONNECTION_STRING is not set. Check the .env at the project root.");

builder.Services.AddSingleton<IMongoClient>(_ => new MongoClient(mongoConn));
builder.Services.AddSingleton<MongoContext>();
builder.Services.AddHostedService<MongoIndexInitializer>();
builder.Services.AddSingleton<IMongoCollection<Interaction>>(sp =>
    sp.GetRequiredService<MongoContext>().Interactions);
builder.Services.AddScoped<IInteractionRepository, InteractionRepository>();

// ============================================================
// STEP 4 — Rest of the standard Web API configuration.
// ============================================================
builder.Services.AddHealthChecks();

// Cache de leitura do catálogo: alivia o Postgres no GET /shows, gargalo do k6.
// Redis compartilhado é preferido quando disponível (necessário para escala horizontal:
// docker compose up --scale database-api=N); memória local como fallback para dev/CI.
var redisConn = builder.Configuration["REDIS_CONNECTION_STRING"]
    ?? Environment.GetEnvironmentVariable("REDIS_CONNECTION_STRING");

if (!string.IsNullOrWhiteSpace(redisConn))
    builder.Services.AddStackExchangeRedisCache(opt => opt.Configuration = redisConn);
else
    builder.Services.AddDistributedMemoryCache();

builder.Services.AddSingleton<CatalogCache>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new()
    {
        Title = "Database API",
        Version = "v1",
        Description = "Internal data-access microservice for Portal Aventura (raw Npgsql, no ORM)."
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();
app.MapHealthChecks("/health");
app.MapControllers();

app.Run();
public partial class Program { }
