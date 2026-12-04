using InferenceService.Repositories;
using InferenceService.Services;
using InferenceService.Services.Strategies;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHealthChecks();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var databaseApiUrl = builder.Configuration["Services:DatabaseApiUrl"]
    ?? Environment.GetEnvironmentVariable("DATABASE_API_URL")
    ?? "http://localhost:5005";

builder.Services.AddHttpClient<IRecommendationsRepository, DatabaseApiRecommendationsRepository>(client =>
{
    client.BaseAddress = new Uri(databaseApiUrl.TrimEnd('/') + "/");
});

builder.Services.AddScoped<IRecommendationStrategyFactory, RecommendationStrategyFactory>();
builder.Services.AddScoped<IRecommendationService, RecommendationService>();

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
