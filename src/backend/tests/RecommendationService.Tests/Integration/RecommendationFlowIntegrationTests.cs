using System.Globalization;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using RecommendationService.Models;
using WireMock.Matchers;
using WireMock.RequestBuilders;
using WireMock.ResponseBuilders;
using WireMock.Server;
using Xunit;

namespace RecommendationService.Tests.Integration;

/// <summary>
/// Integration test of the recommendation-service read path
/// (GET /recommendations with geographic re-ranking).
///
/// The service is an orchestrator: its dependencies are CONSUMED external APIs
/// (inference-service, catalog-service and the Nominatim geocoder). The three are
/// replaced by deterministic HTTP stubs via <b>WireMock.Net</b>, on dynamic
/// ports — no real network. The app boots fully via <see cref="WebApplicationFactory{TEntryPoint}"/>
/// and is exercised only through the observable HTTP contract (black-box).
///
/// Each test method receives a fresh instance of the class (xUnit), so
/// InitializeAsync/DisposeAsync sobem e derrubam os stubs e a app por teste,
/// ensuring full isolation (in-memory cache cleared between scenarios).
/// </summary>
public sealed class RecommendationFlowIntegrationTests : IAsyncLifetime
{
    // Itens devolvidos pelo inference. Precisam ser GUIDs: o CatalogVenueLocator
    // ignores itemIds that are not GUIDs (does not round-trip to the catalog).
    private const string NearGuid = "11111111-1111-1111-1111-111111111111";
    private const string FarGuid = "22222222-2222-2222-2222-222222222222";

    private const string NearVenue = "TeatroSP";   // mesma coord do usuário
    private const string FarVenue = "TeatroRJ";   // ~360 km do usuário

    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    private WireMockServer _inference = null!;
    private WireMockServer _catalog = null!;
    private WireMockServer _nominatim = null!;
    private WebApplicationFactory<Program> _factory = null!;
    private HttpClient _client = null!;

    public Task InitializeAsync()
    {
        _inference = WireMockServer.Start();
        _catalog = WireMockServer.Start();
        _nominatim = WireMockServer.Start();

        // The Program reads these keys INLINE (before Build), so ConfigureAppConfiguration
        // of WebApplicationFactory would arrive too late. Environment variables enter the
        // configuration immediately and with precedence over appsettings (__ becomes :).
        Environment.SetEnvironmentVariable("Services__InferenceServiceUrl", _inference.Url);
        Environment.SetEnvironmentVariable("Services__CatalogServiceUrl", _catalog.Url);
        Environment.SetEnvironmentVariable("Geo__GeocoderBaseUrl", $"{_nominatim.Url}/search");

        _factory = new WebApplicationFactory<Program>();
        _client = _factory.CreateClient();
        return Task.CompletedTask;
    }

    public async Task DisposeAsync()
    {
        Environment.SetEnvironmentVariable("Services__InferenceServiceUrl", null);
        Environment.SetEnvironmentVariable("Services__CatalogServiceUrl", null);
        Environment.SetEnvironmentVariable("Geo__GeocoderBaseUrl", null);

        _client?.Dispose();
        if (_factory is not null) await _factory.DisposeAsync();
        _inference?.Stop();
        _catalog?.Stop();
        _nominatim?.Stop();
    }

    // ───────────────────────── SUCESSO ─────────────────────────

    [Fact]
    public async Task ShouldReRankByProximity_AndCacheGeocoding()
    {
        // Arrange — inference returns 2 items with the SAME score; only proximity breaks the tie.
        StubInference(rank1: FarGuid, rank2: NearGuid);
        StubCatalog(FarGuid, FarVenue);
        StubCatalog(NearGuid, NearVenue);
        StubGeocoderOk(FarVenue, lat: -22.9, lon: -43.1);   // RJ
        StubGeocoderOk(NearVenue, lat: -23.5, lon: -46.6);   // SP (= usuário)

        // Act — user in SP, geoWeight 0.5.
        var response = await _client.GetAsync(
            "/recommendations?userId=u_42&top=10&lat=-23.5&lon=-46.6&geoWeight=0.5");

        // Assert — observable HTTP contract (black-box).
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await response.Content.ReadFromJsonAsync<RecommendationsApiResponse>(Json);

        body.Should().NotBeNull();
        body!.GeoApplied.Should().BeTrue();
        body.ProximityWeight.Should().Be(0.5);
        body.Items.Should().HaveCount(2);

        // The item NEAR the user moves to the top, despite ranking 2nd in the KNN.
        body.Items[0].ItemId.Should().Be(NearGuid);
        body.Items[0].DistanceKm.Should().NotBeNull();
        body.Items.Should().OnlyContain(i => i.DistanceKm != null,
            "ambos os venues foram geocodificados com sucesso");

        // O cache de geocoding funciona: a 2ª chamada NÃO bate de novo no geocoder.
        _nominatim.LogEntries.Count().Should().Be(2, "uma chamada por venue distinto na 1ª request");

        var second = await _client.GetAsync(
            "/recommendations?userId=u_42&top=10&lat=-23.5&lon=-46.6&geoWeight=0.5");
        second.StatusCode.Should().Be(HttpStatusCode.OK);
        _nominatim.LogEntries.Count().Should().Be(2,
            "a 2ª request deve resolver tudo pelo cache, sem novas chamadas ao geocoder");
    }

    // ───────────────────────── ERRO (provider 503) ─────────────────────────

    [Fact]
    public async Task ShouldDegradeGracefully_WhenGeocoderReturns503()
    {
        // Arrange — inference and catalog OK, but the external geocoder goes down (503).
        StubInference(rank1: FarGuid, rank2: NearGuid);
        StubCatalog(FarGuid, FarVenue);
        StubCatalog(NearGuid, NearVenue);
        _nominatim
            .Given(Request.Create().WithPath("/search").UsingGet())
            .RespondWith(Response.Create().WithStatusCode(503));

        // Act
        var response = await _client.GetAsync(
            "/recommendations?userId=u_42&top=10&lat=-23.5&lon=-46.6&geoWeight=0.5");

        // Assert — RELIABILITY: the external provider going down does NOT bring the recommendation down.
        // The service degrades gracefully, returning the KNN top-N without the geographic gain.
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await response.Content.ReadFromJsonAsync<RecommendationsApiResponse>(Json);

        body.Should().NotBeNull();
        body!.Items.Should().HaveCount(2);
        body.Items.Should().OnlyContain(i => i.DistanceKm == null && i.ProximityScore == null,
            "without coordinates (geocoder 503), no item gets a geographic component");

        // The original KNN order is preserved (no item is excluded or penalized).
        body.Items[0].ItemId.Should().Be(FarGuid);
        body.Items[1].ItemId.Should().Be(NearGuid);
    }

    // ───────────────────────── helpers de stub (WireMock.Net) ─────────────────────────

    private void StubInference(string rank1, string rank2)
    {
        var payload = $$"""
        {
          "userId": "u_42",
          "strategy": "item-based",
          "count": 2,
          "items": [
            { "itemId": "{{rank1}}", "score": 0.8, "rank": 1 },
            { "itemId": "{{rank2}}", "score": 0.8, "rank": 2 }
          ]
        }
        """;

        _inference
            .Given(Request.Create().WithPath("/recommendations").UsingGet())
            .RespondWith(Response.Create()
                .WithStatusCode(200)
                .WithHeader("Content-Type", "application/json")
                .WithBody(payload));
    }

    private void StubCatalog(string guid, string venue)
    {
        // Espelha o contrato real do catalog-service (ShowDetailResponse.Venues[].Name):
        // GET /shows/{id} → { "venues": [ { "name": "..." } ] }. The CatalogVenueLocator reads
        // venues[].name; mockar outro shape faz o venue resolver null e o re-ranking sumir.
        _catalog
            .Given(Request.Create().WithPath($"/shows/{guid}").UsingGet())
            .RespondWith(Response.Create()
                .WithStatusCode(200)
                .WithHeader("Content-Type", "application/json")
                .WithBody($$"""{ "venues": [ { "name": "{{venue}}" } ] }"""));
    }

    private void StubGeocoderOk(string venue, double lat, double lon)
    {
        // InvariantCulture required: in a pt-BR locale the double ToString() uses a comma,
        // e o geocoder faz o parse com InvariantCulture (esperando ponto) — comma quebraria.
        var latS = lat.ToString(CultureInfo.InvariantCulture);
        var lonS = lon.ToString(CultureInfo.InvariantCulture);

        _nominatim
            .Given(Request.Create().WithPath("/search").UsingGet()
                .WithParam("q", new WildcardMatcher($"*{venue}*", ignoreCase: true)))
            .RespondWith(Response.Create()
                .WithStatusCode(200)
                .WithHeader("Content-Type", "application/json")
                .WithBody($$"""[ { "lat": "{{latS}}", "lon": "{{lonS}}" } ]"""));
    }
}
