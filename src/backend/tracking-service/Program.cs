using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using TrackingService.Clients;
using TrackingService.Configurations;
using TrackingService.Services;

var builder = WebApplication.CreateBuilder(args);

// --------- Supabase JWT (mesmo issuer/audience do API Gateway) ---------
var supabaseUrl = builder.Configuration["Supabase:Url"]?.TrimEnd('/');
var jwtAudience = builder.Configuration["Supabase:JwtAudience"] ?? "authenticated";

if (string.IsNullOrWhiteSpace(supabaseUrl))
    throw new InvalidOperationException("Supabase:Url not configured.");

var jwtIssuer = $"{supabaseUrl}/auth/v1";

// Fetch the JWKS once at startup, with a shared HttpClient, instead of on
// every token validation. Avoids: (1) creating an HttpClient per request (socket
// exhaustion), (2) sync-over-async on the hot authentication path, and (3) a network round-trip
// on every authenticated call — which would make Supabase a hard per-request dependency.
// Trade-off: rotating the Supabase signing key requires restarting the service;
// GoTrue keys rarely rotate, so it is acceptable for the MVP.
//
// Retry with backoff: in a container (WSL2/Docker Desktop, or behind a TLS proxy) the
// handshake ao Supabase pode falhar nos primeiros segundos do boot. Sem retry, qualquer
// transient hiccup brings the process down and enters a crash-loop, making `docker compose
// up` give up on the service. We try a few times before actually failing.
using var jwksClient = new HttpClient { Timeout = TimeSpan.FromSeconds(10) };
var jwksUrl = $"{jwtIssuer}/.well-known/jwks.json";

const int maxAttempts = 10;
string? jwksJson = null;
for (var attempt = 1; attempt <= maxAttempts; attempt++)
{
    try
    {
        jwksJson = jwksClient.GetStringAsync(jwksUrl).GetAwaiter().GetResult();
        break;
    }
    catch (HttpRequestException ex) when (attempt < maxAttempts)
    {
        Console.WriteLine($"[startup] Falha ao buscar JWKS (tentativa {attempt}/{maxAttempts}): {ex.Message}. Retentando em 3s...");
        Thread.Sleep(TimeSpan.FromSeconds(3));
    }
}

var signingKeys = new JsonWebKeySet(jwksJson).GetSigningKeys();

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwtIssuer,

            ValidateAudience = true,
            ValidAudience = jwtAudience,

            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,

            // Preserva o claim "sub" original em vez de remapear para ClaimTypes.NameIdentifier;
            // the controller reads User.FindFirstValue("sub") directly.
            NameClaimType = "sub",

            IssuerSigningKeys = signingKeys
        };
    });

builder.Services.AddAuthorization();

// --------- Tracking options (pseudonymization secret) ---------
builder.Services
    .AddOptions<TrackingOptions>()
    .Bind(builder.Configuration.GetSection("Tracking"))
    .Validate(o => !string.IsNullOrWhiteSpace(o.PseudonymizationSecret),
        "Tracking:PseudonymizationSecret is required.")
    .ValidateOnStart();

// --------- Domain services ---------
builder.Services.AddSingleton<IPseudonymizer, Pseudonymizer>();
builder.Services.AddScoped<IInteractionService, InteractionService>();

// --------- HttpClient for the Database API ---------
var databaseApiUrl = builder.Configuration["Services:DatabaseApiUrl"]
    ?? Environment.GetEnvironmentVariable("DATABASE_API_URL")
    ?? "http://localhost:5005";

builder.Services.AddHttpClient<IDatabaseApiClient, DatabaseApiClient>(client =>
{
    client.BaseAddress = new Uri(databaseApiUrl.TrimEnd('/') + "/");
});

// --------- Standard Web API ---------
builder.Services.AddHealthChecks();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Aventura - Tracking Service",
        Version = "v1",
        Description = "Tracking of user interactions and behavior on the Aventura platform."
    });

    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Provide the JWT token obtained via /auth/login. Example: Bearer {token}"
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthentication();
app.UseAuthorization();
app.MapHealthChecks("/health");
app.MapControllers();

app.Run();

// Make the Program class accessible to the test project (not strictly necessary here,
// but enables integration tests in the future without changing this file).
public partial class Program { }
