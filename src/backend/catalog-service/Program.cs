using CatalogService.Cache;
using CatalogService.Clients;
using CatalogService.Services;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddScoped<ICatalogService, CatalogService.Services.CatalogService>();

builder.Services.AddHealthChecks();

builder.Services.AddDistributedMemoryCache();
builder.Services.AddSingleton<VhsCache>();

builder.Services.AddHttpClient<IGeocodingService, NominatimGeocodingService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Aventura - Catalog Service",
        Version = "v1",
        Description = "Management of the Aventura platform show catalog."
    });
    var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
        options.IncludeXmlComments(xmlPath);
});

var databaseApiUrl = builder.Configuration["Services:DatabaseApiUrl"]
    ?? Environment.GetEnvironmentVariable("DATABASE_API_URL")
    ?? "http://database-api:8080";

builder.Services.AddHttpClient<IDatabaseApiClient, DatabaseApiClient>(client =>
{
    client.BaseAddress = new Uri(databaseApiUrl.TrimEnd('/') + "/");
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "Catalog Service v1");
        options.RoutePrefix = "swagger";
    });
}

app.UseAuthorization();
app.MapHealthChecks("/health");
app.MapControllers();

app.Run();

// Needed so WebApplicationFactory<Program> can access this class in the tests
public partial class Program { }
