using Microsoft.OpenApi.Models;
using RecommendationService.Clients;
using RecommendationService.Configurations;
using RecommendationService.Services;

var builder = WebApplication.CreateBuilder(args);

// --------- Options ---------
builder.Services.Configure<GeoOptions>(builder.Configuration.GetSection("Geo"));

var inferenceUrl = builder.Configuration["Services:InferenceServiceUrl"]
    ?? Environment.GetEnvironmentVariable("INFERENCE_SERVICE_URL")
    ?? "http://localhost:5006";

var catalogUrl = builder.Configuration["Services:CatalogServiceUrl"]
    ?? Environment.GetEnvironmentVariable("CATALOG_SERVICE_URL")
    ?? "http://localhost:5002";

// --------- HTTP clients for neighboring services ---------
builder.Services.AddHttpClient<IInferenceClient, InferenceClient>(c =>
{
    c.BaseAddress = new Uri(inferenceUrl.TrimEnd('/') + "/");
    c.Timeout = TimeSpan.FromSeconds(5);
});

builder.Services.AddHttpClient<IVenueLocator, CatalogVenueLocator>(c =>
{
    c.BaseAddress = new Uri(catalogUrl.TrimEnd('/') + "/");
    c.Timeout = TimeSpan.FromSeconds(5);
});

builder.Services.AddHttpClient<IGeocoder, NominatimGeocoder>(c =>
{
    c.Timeout = TimeSpan.FromSeconds(5);
});

// --------- Domain services ---------
builder.Services.AddMemoryCache();
builder.Services.AddSingleton<IDistanceCalculator, HaversineDistanceCalculator>();
builder.Services.AddScoped<IGeoReRanker, GeoReRanker>();
builder.Services.AddScoped<IRecommendationOrchestrator, RecommendationOrchestrator>();

builder.Services.AddHealthChecks();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Aventura - Recommendation Service",
        Version = "v1",
        Description = "Orchestrates recommendation delivery: lookup on inference + online geographic re-ranking."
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

public partial class Program;
