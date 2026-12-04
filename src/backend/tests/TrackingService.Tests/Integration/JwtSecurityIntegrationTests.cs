using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text.Json;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using Moq;
using TrackingService.Clients;
using TrackingService.Models;
using WireMock.RequestBuilders;
using WireMock.ResponseBuilders;
using WireMock.Server;
using Xunit;

namespace TrackingService.Tests.Integration;

/// <summary>
/// Testes de segurança JWT (RNF de segurança — #288) do tracking-service, a rota protegida
/// (<c>[Authorize]</c>) que recebe interações. Usa o pipeline JwtBearer REAL (não o
/// TestAuthHandler): uma chave RSA de teste é publicada no JWKS simulado (WireMock), e os
/// tokens são assinados/forjados pelo próprio teste. Determinístico e sem rede.
///
/// Critério de aprovação (RNF de segurança): a rota só aceita requisições com um JWT
/// íntegro, não expirado, do issuer e audience esperados; qualquer outra condição retorna
/// 401 Unauthorized. Cada teste abaixo fixa um desses critérios.
/// </summary>
public sealed class JwtSecurityIntegrationTests : IAsyncLifetime
{
    private const string Audience = "authenticated";
    private const string Kid = "test-signing-key";

    private readonly WireMockServer _supabase = WireMockServer.Start();
    private readonly RSA _trustedRsa = RSA.Create(2048);   // chave publicada no JWKS (confiável)
    private readonly RSA _attackerRsa = RSA.Create(2048);  // chave NÃO publicada (assinatura forjada)
    private readonly Mock<IDatabaseApiClient> _databaseApi = new();

    private WebApplicationFactory<Program> _factory = null!;
    private HttpClient _client = null!;
    private string _issuer = null!;

    public Task InitializeAsync()
    {
        _issuer = $"{_supabase.Urls[0]}/auth/v1";

        // Publica a chave pública confiável no JWKS, no caminho real consultado no startup.
        var trustedKey = new RsaSecurityKey(_trustedRsa) { KeyId = Kid };
        _supabase
            .Given(Request.Create().WithPath("/auth/v1/.well-known/jwks.json").UsingGet())
            .RespondWith(Response.Create()
                .WithStatusCode(200)
                .WithHeader("Content-Type", "application/json")
                .WithBody(BuildJwks(trustedKey)));

        Environment.SetEnvironmentVariable("Supabase__Url", _supabase.Urls[0]);

        _factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            builder.ConfigureTestServices(services =>
            {
                services.AddSingleton<IDatabaseApiClient>(_databaseApi.Object);
            });
            builder.UseSetting("Tracking:PseudonymizationSecret",
                "a-fake-test-secret-with-sufficient-length-12345");
        });

        _client = _factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });
        _databaseApi
            .Setup(x => x.PostInteractionAsync(It.IsAny<InteractionDocument>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        return Task.CompletedTask;
    }

    public Task DisposeAsync()
    {
        Environment.SetEnvironmentVariable("Supabase__Url", null);
        _client.Dispose();
        _factory.Dispose();
        _supabase.Stop();
        _trustedRsa.Dispose();
        _attackerRsa.Dispose();
        return Task.CompletedTask;
    }

    // ---------------- Critério: token válido é aceito (controle positivo) ----------------

    [Fact]
    public async Task ProtectedRoute_WithValidToken_Returns202()
    {
        var token = CreateToken(_trustedRsa, Kid, _issuer, Audience, expires: DateTime.UtcNow.AddMinutes(10));

        var response = await Post(token);

        response.StatusCode.Should().Be(HttpStatusCode.Accepted);
    }

    // ---------------- Critério: sem token → 401 ----------------

    [Fact]
    public async Task ProtectedRoute_WithoutToken_Returns401()
    {
        var response = await Post(token: null);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    // ---------------- Critério: assinatura forjada (chave não confiável) → 401 ----------------

    [Fact]
    public async Task ProtectedRoute_WithTokenSignedByUntrustedKey_Returns401()
    {
        var forged = CreateToken(_attackerRsa, "attacker-kid", _issuer, Audience, expires: DateTime.UtcNow.AddMinutes(10));

        var response = await Post(forged);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    // ---------------- Critério: token expirado → 401 ----------------

    [Fact]
    public async Task ProtectedRoute_WithExpiredToken_Returns401()
    {
        // Além da tolerância padrão de clock skew (5 min) do JwtBearer.
        var expired = CreateToken(_trustedRsa, Kid, _issuer, Audience, expires: DateTime.UtcNow.AddMinutes(-10));

        var response = await Post(expired);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    // ---------------- Critério: audience divergente → 401 ----------------

    [Fact]
    public async Task ProtectedRoute_WithWrongAudience_Returns401()
    {
        var wrongAud = CreateToken(_trustedRsa, Kid, _issuer, "outro-audience", expires: DateTime.UtcNow.AddMinutes(10));

        var response = await Post(wrongAud);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    // ---------------- Critério: issuer divergente → 401 ----------------

    [Fact]
    public async Task ProtectedRoute_WithWrongIssuer_Returns401()
    {
        var wrongIss = CreateToken(_trustedRsa, Kid, "https://issuer-falso/auth/v1", Audience, expires: DateTime.UtcNow.AddMinutes(10));

        var response = await Post(wrongIss);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    // ---------------- helpers ----------------

    private Task<HttpResponseMessage> Post(string? token)
    {
        var request = new HttpRequestMessage(HttpMethod.Post, "/tracking/interactions")
        {
            Content = JsonContent.Create(new TrackingEventRequest { Type = "click", EventId = "lion-king-show" })
        };
        if (token is not null)
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return _client.SendAsync(request);
    }

    private static string CreateToken(RSA rsa, string kid, string issuer, string audience, DateTime expires)
    {
        var signingKey = new RsaSecurityKey(rsa) { KeyId = kid };
        var descriptor = new SecurityTokenDescriptor
        {
            Issuer = issuer,
            Audience = audience,
            NotBefore = DateTime.UtcNow.AddMinutes(-2),
            IssuedAt = DateTime.UtcNow.AddMinutes(-2),
            Expires = expires,
            Claims = new Dictionary<string, object> { ["sub"] = "11111111-1111-1111-1111-111111111111" },
            SigningCredentials = new SigningCredentials(signingKey, SecurityAlgorithms.RsaSha256),
        };
        return new JsonWebTokenHandler().CreateToken(descriptor);
    }

    // JWKS com a chave pública RSA confiável (formato { "keys": [ <jwk> ] }).
    private static string BuildJwks(RsaSecurityKey key)
    {
        var jwk = JsonWebKeyConverter.ConvertFromRSASecurityKey(key);
        var entry = new Dictionary<string, string>
        {
            ["kty"] = jwk.Kty,
            ["use"] = "sig",
            ["alg"] = "RS256",
            ["kid"] = jwk.Kid,
            ["n"] = jwk.N,
            ["e"] = jwk.E,
        };
        return JsonSerializer.Serialize(new { keys = new[] { entry } });
    }
}
